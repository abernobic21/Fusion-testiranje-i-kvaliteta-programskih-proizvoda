using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;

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
                using(var teamMemberRepository = new TeamMemberRepository())
                using(var taskRepository = new TaskRepository())
                {
                    var teamMemberService = new TeamMemberService(teamMemberRepository);
                    var taskService = new TaskService(taskRepository);
                    var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(SelectedProject, taskService, teamMemberService);
					PdfGenerator pdfGenerator = new PdfGenerator(projectReportPdfContentGenerator);
					pdfGenerator.GeneratePdf(selectedPath);
				}

            }
        }

        private void LoadTaskData() {
            using (var taskRepository = new TaskRepository())
            {
                TaskService taskService = new TaskService(taskRepository);
                dgTasks.ItemsSource = taskService.GetTasksByProjectId(SelectedProject.Id);
            }
            ChangeTaskDataGridColumnHeaders();
        }

        private void LoadAllTeamMembers() {
            using (var teamMemberRepository = new TeamMemberRepository()) 
            {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                dgTeamMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
            }
            ChangeTeamMembersDataGridColumnHeaders();
        }
        private void ChangeTaskDataGridColumnHeaders() {
            HideTaskHeaders();
            ChangeTaskDateFormats();
            ChangeTaskHeadersIndexes();
            RenameTaskHeaders();
        }

        private void HideTaskHeaders() {
            var headersToHide = new List<string> { "Id", "Description", "ProjectId", "TaskStatusId", "TaskPriorityId", "Assignees", "Project" };
            dgTasks.HideHeaders(headersToHide);
        }

        private void ChangeTaskHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Name", 0 },
                { "StartTime", 1 },
                { "Deadline", 2 },
                { "FinishTime", 3 },
                { "TaskPriority", 4 },
                { "TaskStatus", 5 },
                { "Expenses", 6 }
            };
            dgTasks.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameTaskHeaders() {
            var headerNames = new Dictionary<string, string>
            {           
                { "Name", "Naziv" },
                { "StartTime", "Vrijeme početka" },
                { "FinishTime", "Vrijeme završetka" },
                { "Deadline", "Rok" },
                { "TaskPriority", "Prioritet" },
                { "TaskStatus", "Status" },
                { "Expenses", "Troškovi" }
            };
            dgTasks.RenameHeaders(headerNames);
        }

        private void ChangeTaskDateFormats() {
            dgTasks.SetStandardDateFormat("StartDate");
            dgTasks.SetStandardDateFormat("FinishDate");
            dgTasks.SetStandardDateFormat("Deadline");
        }

        private void ChangeTeamMembersDataGridColumnHeaders() {
            HideTeamMembersHeaders();
            ChangeTeamMemberHeadersIndexes();
            RenameTeamMemberHeaders();
        }

        private void HideTeamMembersHeaders() {
            var headersToHide = new List<string> { "UserId", "ProjectId", "ProjectRoleId", "InviteAccepted", "Project", "Assignees", "Attendees", "Project", "Description" };
            dgTeamMembers.HideHeaders(headersToHide);
        }

        private void ChangeTeamMemberHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "User", 0 },
                { "ProjectRole", 1 },
            };
            dgTeamMembers.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameTeamMemberHeaders() {
            var headerNames = new Dictionary<string, string>
            {
                { "User", "Korisničko ime" },
                { "ProjectRole", "Uloga" },
            };
            dgTeamMembers.RenameHeaders(headerNames);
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
