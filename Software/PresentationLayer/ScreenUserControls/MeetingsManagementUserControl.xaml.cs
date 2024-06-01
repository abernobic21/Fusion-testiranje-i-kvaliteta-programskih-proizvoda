using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for MeetingsManagementUserControl.xaml
    /// /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class MeetingsManagementUserControl : System.Windows.Controls.UserControl {
        private Project SelectedProject;
        public MeetingsManagementUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            MeetingService meetingService = new MeetingService();
            dgScheaduledMeetings.ItemsSource = meetingService.GetScheaduledMeetingsByProjectId(SelectedProject.Id);
            dgFinishedMeetings.ItemsSource = meetingService.GetFinishedMeetingsByProjectId(SelectedProject.Id);
            btnBack.Content = new BackButton();
            SetButtonsByUsersProjectRole();
            ChangeScheaduledMeetingsHeader();
            ChangeFinishedMeetingsHeader();
        }
        private void SetButtonsByUsersProjectRole() {
            if (!ProjectAuthorizer.IsProjectLeader()) {
                btnAddMeeting.Visibility = Visibility.Collapsed;
                btnDeleteMeeting.Visibility = Visibility.Collapsed;
                btnGenerateMeetingReport.Visibility = Visibility.Collapsed;
                btnMeetingDetails.Visibility = Visibility.Collapsed;
            }
        }

        private void btnGenerateMeetingReport_Click(object sender, RoutedEventArgs e) {
            Meeting selectedMeeting = dgFinishedMeetings.SelectedItem as Meeting;
            
            if (selectedMeeting == null) {
                return;
            }
            string selectedPath = GetSavePath();

            if (selectedPath != null) {
                PdfGenerator pdfGenerator = new PdfGenerator(new MeetingReportPdfContentGenerator(selectedMeeting));
                try
                {
                    System.Threading.Tasks.Task.Run(() =>
                    {
                        pdfGenerator.GeneratePdf(selectedPath);
                    });

                }
                catch (PdfGenerationException ex)
                {
                    System.Windows.MessageBox.Show(ex.Info, "Greška kod generiranja PDF izvještaja", MessageBoxButton.OK,MessageBoxImage.Error);
                }
            }
        }

        private void btnDeleteMeeting_Click(object sender, RoutedEventArgs e) {
            var selectedMeeting = dgScheaduledMeetings.SelectedItem as Meeting;
            if (selectedMeeting != null) {
                MeetingService meetingService = new MeetingService();
                meetingService.RemoveMeeting(selectedMeeting);
                dgScheaduledMeetings.ItemsSource = meetingService.GetScheaduledMeetingsByProjectId(SelectedProject.Id);
                ChangeScheaduledMeetingsHeader();
            }
        }

        private void btnAddMeeting_Click(object sender, RoutedEventArgs e) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new CreateMeetingUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

        private void btnMeetingDetails_Click(object sender, RoutedEventArgs e) {
            var selectedMeeting = dgScheaduledMeetings.SelectedItem as Meeting;
            if (selectedMeeting != null) {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                try {
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new MeetingDetailsUserControl(selectedMeeting);
                } catch (Exception ex) {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }

        private string GetSavePath() {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF datoteke (*.pdf)|*.pdf";
            saveFileDialog.Title = "Odaberi mjesto za spremanje PDF-a";
            saveFileDialog.DefaultExt = "pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                return saveFileDialog.FileName;
            } else {
                return null;
            }
        }

        private void dgScheaduledMeetings_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            dgFinishedMeetings.SelectedItem = null;
        }

        private void dgFinishedMeetings_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            dgScheaduledMeetings.SelectedItem = null;
        }

        private void ChangeScheaduledMeetingsHeader() {
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Id").Visibility = Visibility.Hidden;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Visibility = Visibility.Hidden;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Record").Visibility = Visibility.Hidden;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Attendees").Visibility = Visibility.Hidden;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").Visibility = Visibility.Hidden;

            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Subject").DisplayIndex = 0;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime").DisplayIndex = 1;
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").DisplayIndex = 2;

            var holdingTimeColumn = dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime") as DataGridTextColumn;
            var binding = holdingTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy hh:MM";

            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Subject").Header = "Predmet";
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Header = "Projekt";
            dgScheaduledMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime").Header = "Vrijeme početka";
        }

        private void ChangeFinishedMeetingsHeader() {
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Id").Visibility = Visibility.Hidden;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Visibility = Visibility.Hidden;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Record").Visibility = Visibility.Hidden;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Attendees").Visibility = Visibility.Hidden;
            
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Subject").DisplayIndex = 0;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime").DisplayIndex = 1;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").DisplayIndex = 2;
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").DisplayIndex = 3;

            var holdingTimeColumn = dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime") as DataGridTextColumn;
            var binding = holdingTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy hh:MM";

            var finishTimeColumn = dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime") as DataGridTextColumn;
            binding = finishTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy hh:MM";

            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Subject").Header = "Predmet";
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Header = "Projekt";
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime").Header = "Vrijeme početka";
            dgFinishedMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").Header = "Vrijeme završetka";
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
    }
}
