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
            dgTeamMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
            ChangeTeamMembersDataGridColumnHeaders();
        }
        private void ChangeTaskDataGridColumnHeaders() {
            HideTaskHeaders();
            ChangeTaskDateFormats();
            ChangeTaskHeadersIndexes();
            RenameTaskHeaders();
        }

        private void HideTaskHeaders() {
            var headersToHide = new List<string> { "Id", "ProjectId", "TaskStatusId", "TaskPriorityId", "Assignees", "Project" };
            foreach (var header in headersToHide) {
                var column = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null) {
                    column.Visibility = Visibility.Hidden;
                }
            }
        }

        private void ChangeTaskDateFormats() {
            var dateHeaders = new List<string> { "StartTime", "FinishTime", "Deadline" };
            foreach (var header in dateHeaders) {
                var column = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == header) as DataGridTextColumn;
                if (column != null) {
                    var binding = column.Binding as System.Windows.Data.Binding;
                    if (binding != null) {
                        binding.StringFormat = "dd.MM.yyyy hh:MM";
                    }
                }
            }
        }

        private void ChangeTaskHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int> {
                { "Name", 0 },
                { "Description", 1 },
                { "StartTime", 2 },
                { "Deadline", 3 },
                { "FinishTime", 4 },
                { "TaskPriority", 5 },
                { "TaskStatus", 6 },
                { "Expenses", 7 }
            };
            foreach (var index in headerIndexes) {
                var column = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == index.Key);
                if (column != null) {
                    column.DisplayIndex = index.Value;
                }
            }
        }

        private void RenameTaskHeaders() {
            var headerMappings = new Dictionary<string, string> {
                { "Name", "Naziv" },
                { "Description", "Opis" },
                { "StartTime", "Vrijeme početka" },
                { "FinishTime", "Vrijeme završetka" },
                { "Deadline", "Rok" },
                { "TaskPriority", "Prioritet" },
                { "TaskStatus", "Status" },
                { "Expenses", "Troškovi" }
            };
            foreach (var mapping in headerMappings) {
                var column = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == mapping.Key);
                if (column != null) {
                    column.Header = mapping.Value;
                }
            }
        }

        private void ChangeTeamMembersDataGridColumnHeaders() {
            HideTeamMembersHeaders();
            ChangeTeamMemberHeadersIndexes();
            RenameTeamMemberHeaders();
        }

        private void HideTeamMembersHeaders() {
            var headersToHide = new List<string> { "UserId", "ProjectId", "ProjectRoleId", "InviteAccepted", "Project", "Assignees","Attendees", "Project", "Description" };
            foreach (var header in headersToHide) {
                var column = dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null) {
                    column.Visibility = Visibility.Hidden;
                }
            }
        }

        private void ChangeTeamMemberHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int> {
                { "User", 0 },
                { "ProjectRole", 1 },
            };
            foreach (var index in headerIndexes) {
                var column = dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == index.Key);
                if (column != null) {
                    column.DisplayIndex = index.Value;
                }
            }
        }

        private void RenameTeamMemberHeaders() {
            var headerMappings = new Dictionary<string, string> {
                { "User", "Korisničko ime" },
                { "ProjectRole", "Uloga" },
            };
            foreach (var mapping in headerMappings) {
                var column = dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == mapping.Key);
                if (column != null) {
                    column.Header = mapping.Value;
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
