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
    /// Interaction logic for FinishedProjectDetailsUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class FinishedProjectDetailsUserControl : System.Windows.Controls.UserControl {
        private Project SelectedProject;
        public FinishedProjectDetailsUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            lblProjectName.Content = "Projekt: " + SelectedProject.Name;
            btnBack.Content = new BackButton();
            LoadAllTeamMembers();
            LoadTaskData();
        }
        private void btnProjectStatistics_Click(object sender, RoutedEventArgs e) {
            try {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectStatisticsUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

        private void btnGeneratePdfReport_Click(object sender, RoutedEventArgs e) {
            string selectedPath = GetSavePath();

            if (selectedPath != null) {
                PdfGenerator pdfGenerator = new PdfGenerator(new ProjectReportPdfContentGenerator(SelectedProject));
                pdfGenerator.GeneratePdf(selectedPath);
            }
        }

        private void LoadTaskData() {
            var taskService = new TaskService();
            dgTasks.ItemsSource = taskService.GetTasksByProjectId(SelectedProject.Id);
            ChangeTaskDataGridColumnHeaders();
        }

        private void LoadAllTeamMembers() {
            var teamMemberService = new TeamMemberService();
            dgTeamMembers.ItemsSource = teamMemberService.GetTeamMembersByProjectId(SelectedProject.Id);
            dgTeamMembers.Columns[3].Visibility = Visibility.Hidden;
            dgTeamMembers.Columns[4].Visibility = Visibility.Hidden;
            dgTeamMembers.Columns[5].Visibility = Visibility.Hidden;
            dgTeamMembers.Columns[6].Visibility = Visibility.Hidden;
        }
        private void ChangeTaskDataGridColumnHeaders() {

            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Id").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskStatusId").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskPriorityId").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Assignees").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Visibility = Visibility.Hidden;

            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").DisplayIndex = 0;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").DisplayIndex = 1;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "StartTime").DisplayIndex = 2;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").DisplayIndex = 3;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").DisplayIndex = 4;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskPriority").DisplayIndex = 5;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskStatus").DisplayIndex = 6;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Expenses").DisplayIndex = 7;

            var finishTimeColumn = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime") as DataGridTextColumn;
            var binding = finishTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var startTimeColumn = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "StartTime") as DataGridTextColumn;
            binding = finishTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var deadlineColumn = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline") as DataGridTextColumn;
            binding = deadlineColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy";

            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Header = "Opis";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").Header = "Rok";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Expenses").Header = "Troškovi";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "StartTime").Header = "Vrijeme početka";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").Header = "Vrijeme Završetka";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskPriority").Header = "Prioritet";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskStatus").Header = "Status";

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

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new FinishedProjectsUserControl();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
    }
}
