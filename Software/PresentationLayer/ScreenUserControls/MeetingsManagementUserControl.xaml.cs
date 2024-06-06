using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using DataGrid = System.Windows.Controls.DataGrid;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for MeetingsManagementUserControl.xaml
    /// /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class MeetingsManagementUserControl : System.Windows.Controls.UserControl
    {
        private Project SelectedProject;
        public MeetingsManagementUserControl(Project selectedProject)
        {
            InitializeComponent();
            SelectedProject = selectedProject;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            using (var meetingRepository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(meetingRepository);
                dgScheaduledMeetings.ItemsSource = meetingService.GetScheaduledMeetingsByProjectId(SelectedProject.Id);
                dgFinishedMeetings.ItemsSource = meetingService.GetFinishedMeetingsByProjectId(SelectedProject.Id);
            }

            btnBack.Content = new BackButton();
            SetButtonsByUsersProjectRole();
            ChangeScheaduledMeetingsHeader();
            ChangeFinishedMeetingsHeader();
        }
        private void SetButtonsByUsersProjectRole()
        {
            if (!ProjectAuthorizer.IsProjectLeader())
            {
                btnAddMeeting.Visibility = Visibility.Collapsed;
                btnDeleteMeeting.Visibility = Visibility.Collapsed;
                btnGenerateMeetingReport.Visibility = Visibility.Collapsed;
                btnMeetingDetails.Visibility = Visibility.Collapsed;
            }
        }

        private void btnGenerateMeetingReport_Click(object sender, RoutedEventArgs e)
        {
            Meeting selectedMeeting = dgFinishedMeetings.SelectedItem as Meeting;

            if (selectedMeeting == null)
            {
                return;
            }
            string selectedPath = GetSavePath();

            if (selectedPath != null)
            {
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
                    System.Windows.MessageBox.Show(ex.Info, "Greška kod generiranja PDF izvještaja", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnDeleteMeeting_Click(object sender, RoutedEventArgs e)
        {
            var selectedMeeting = dgScheaduledMeetings.SelectedItem as Meeting;
            if (selectedMeeting != null)
            {
                using (var meetingRepository = new MeetingRepository())
                {
                    MeetingService meetingService = new MeetingService(meetingRepository);
                    meetingService.RemoveMeeting(selectedMeeting);
                    dgScheaduledMeetings.ItemsSource = meetingService.GetScheaduledMeetingsByProjectId(SelectedProject.Id);
                }
                ChangeScheaduledMeetingsHeader();
            }
        }

        private void btnAddMeeting_Click(object sender, RoutedEventArgs e)
        {
            ChangeContent(new CreateMeetingUserControl(SelectedProject));
        }

        private void btnMeetingDetails_Click(object sender, RoutedEventArgs e)
        {
            var selectedMeeting = dgScheaduledMeetings.SelectedItem as Meeting;
            if (selectedMeeting != null)
            {
                ChangeContent(new MeetingDetailsUserControl(selectedMeeting));
            }
        }

        private void ChangeContent(System.Windows.Controls.UserControl newContent)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                try
                {
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    if (mainUserControl != null)
                    {
                        mainUserControl.contentControl.Content = newContent;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }

        private string GetSavePath()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF datoteke (*.pdf)|*.pdf";
            saveFileDialog.Title = "Odaberi mjesto za spremanje PDF-a";
            saveFileDialog.DefaultExt = "pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                return saveFileDialog.FileName;
            }
            else
            {
                return null;
            }
        }

        private void dgScheaduledMeetings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dgFinishedMeetings.SelectedItem = null;
        }

        private void dgFinishedMeetings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dgScheaduledMeetings.SelectedItem = null;
        }

        private void ChangeMeetingsHeader(DataGrid dgMeetings, bool isScheduledMeetingsHeader)
        {
            HideHeader(dgMeetings, isScheduledMeetingsHeader);
            ChangeHeadersIndexes(dgMeetings, isScheduledMeetingsHeader);
            SetDateTimeFormat(dgMeetings, isScheduledMeetingsHeader);
            RenameHeaders(dgMeetings, isScheduledMeetingsHeader);
        }

        private void HideHeader(DataGrid dgMeetings, bool isScheduledMeetingsHeader)
        {
            var headersToHide = new List<string> { "Id", "ProjectId", "Description", "Record", "Attendees" };
            if (isScheduledMeetingsHeader)
            {
                headersToHide.Add("FinishTime");
            }
            dgMeetings.HideHeaders(headersToHide);
        }

        private void ChangeHeadersIndexes(DataGrid dgMeetings, bool isScheduledMeetingsHeader)
        {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Subject", 0 },
                { "HoldingTime", 1 },
                { "Project", isScheduledMeetingsHeader ? 2 : 3 }
            };
            if (!isScheduledMeetingsHeader)
            {
                headerIndexes["FinishTime"] = 2;
            }
            dgMeetings.ChangeHeaderIndexes(headerIndexes);
        }

        private void SetDateTimeFormat(DataGrid dgMeetings, bool isScheduledMeetingsHeader)
        {
            var dateTimeHeaders = new List<string> { "HoldingTime" };
            if (!isScheduledMeetingsHeader)
            {
                dateTimeHeaders.Add("FinishTime");
            }
            foreach (var header in dateTimeHeaders)
            {
                dgMeetings.SetStandardDateTimeFormat(header);
            }
        }

        private void RenameHeaders(DataGrid dgMeetings, bool isScheduledMeetingsHeader)
        {
            var headerNames = new Dictionary<string, string>
                {
                    { "Subject", "Predmet" },
                    { "Project", "Projekt" },
                    { "HoldingTime", "Vrijeme početka" }
                };
            if (!isScheduledMeetingsHeader)
            {
                headerNames["FinishTime"] = "Vrijeme završetka";
            }
            dgMeetings.RenameHeaders(headerNames);
        }

        private void ChangeScheaduledMeetingsHeader()
        {
            ChangeMeetingsHeader(dgScheaduledMeetings, true);
        }

        private void ChangeFinishedMeetingsHeader()
        {
            ChangeMeetingsHeader(dgFinishedMeetings, false);
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ChangeContent(new ProjectDetailsUserControl(SelectedProject));
        }
    }
}