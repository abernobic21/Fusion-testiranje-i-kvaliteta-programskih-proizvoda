using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Forms;
using SaveFileDialog = System.Windows.Forms.SaveFileDialog;
using BusinessLogicLayer.PDF_generation;
using PresentationLayer.UserControls;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Authorization;
using System.Collections.Generic;
using PresentationLayer.SupportUserControls;
using DataAccessLayer.EntitiyRepositories;

namespace PresentationLayer.ScreenUserControls {

    public partial class ProjectDetailsUserControl : System.Windows.Controls.UserControl
    {
        private Project SelectedProject;
        public ProjectDetailsUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
            SetProjectRole();
            tasksControl.Content = new ProjectDetailsTasksUserControl(selectedProject);
        }

        private void SetProjectRole() {
            using (var teamMemberRepository = new TeamMemberRepository()) {
                var teamMemberService = new TeamMemberService(teamMemberRepository);
                int loggedInUserId = Authenticator.LoggedInUser.Id;
                ProjectAuthorizer.SetProjectRole(SelectedProject.Id, loggedInUserId, teamMemberService);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            lblProjectName.Content = "Projekt: " + SelectedProject.Name;

            btnDeleteProject.Content = new DeleteButton();
            btnEditProject.Content = new EditButton();
            btnLeaveProject.Content = new LeaveButton();

            LoadAllTeamMembers();
            SetButtonsByUsersProjectRole();
        }

        private void SetButtonsByUsersProjectRole() {
            if (ProjectAuthorizer.IsProjectLeader()) {
                btnLeaveProject.Visibility = Visibility.Collapsed;

            }
            else {
                btnDeleteProject.Visibility = Visibility.Collapsed;
                btnEditProject.Visibility = Visibility.Collapsed;
                btnDeleteMember.Visibility = Visibility.Collapsed;
                btnAddMember.Visibility = Visibility.Collapsed;
                btnFinishProject.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadAllTeamMembers()
        {
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                dgTeamMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
            }
            ChangeTeamMembersDataGridColumnHeaders();
        }

        private void ChangeTeamMembersDataGridColumnHeaders()
        {
            HideTeamMembersHeaders();
            ChangeTeamMembersHeadersIndexes();
            RenameTeamMembersHeaders();
        }

        private void HideTeamMembersHeaders() {
            var headersToHide = new List<string> { "UserId", "ProjectId", "InviteAccepted", "ProjectRoleId", "Assignees", "Project", "Attendees" };
            dgTeamMembers.HideHeaders(headersToHide);
        }

        private void ChangeTeamMembersHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "User", 0 },
                { "ProjectRole", 1 },
            };
            dgTeamMembers.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameTeamMembersHeaders() {
            var headerNames = new Dictionary<string, string>
            {
                { "User", "Korisničko ime" },
                { "ProjectRole", "Uloga" },
            };
            dgTeamMembers.RenameHeaders(headerNames);
        }


        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnAddMember_Click(object sender, RoutedEventArgs e)
        {
            AddMemberUserControl addMemberUserControl = new AddMemberUserControl(SelectedProject);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            mainUserControl.contentControl.Content = addMemberUserControl;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnDeleteMember_Click(object sender, RoutedEventArgs e)
        {
            TeamMember selectedMember = dgTeamMembers.SelectedItem as TeamMember;
            ProjectRole projectLeaderRole;
            
            using (var projectRoleRepository = new ProjectRoleRepository()) 
            {
                ProjectRoleService projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectLeaderRole = projectRoleService.GetProjectLeaderRole();
            }

            if(selectedMember != null && selectedMember.ProjectRole.Id != projectLeaderRole.Id)
            {
                lblMemberDeletionWarning.Visibility = Visibility.Collapsed;
                using (var teamMemberRepository = new TeamMemberRepository()) {
                    TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                    teamMemberService.RemoveTeamMember(selectedMember);
                }
                LoadAllTeamMembers();
            }
            else
            {
                lblMemberDeletionWarning.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        private void btnGeneratePdfReport_Click(object sender, RoutedEventArgs e)
        {
            string selectedPath = GetSavePath();
            if(selectedPath != null) {
                try
                {
                    System.Threading.Tasks.Task.Run(() =>
                    {
                        GeneratePdf(selectedPath);
                    }); 
                }
                catch(PdfGenerationException ex)
                {
                    System.Windows.MessageBox.Show(ex.Info, "Greška kod generiranja PDF izvještaja", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        }

        private void GeneratePdf(string savePath)
        {
			using (var teamMemberRepository = new TeamMemberRepository())
			using (var taskRepository = new TaskRepository())
			{
				var teamMemberService = new TeamMemberService(teamMemberRepository);
				var taskService = new TaskService(taskRepository);
				var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(SelectedProject, taskService, teamMemberService);
				PdfGenerator pdfGenerator = new PdfGenerator(projectReportPdfContentGenerator);

				pdfGenerator.GeneratePdf(savePath);
			}
		}


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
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

        private void btnProjectStatistics_Click(object sender, RoutedEventArgs e) {
            
            try {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectStatisticsUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

        private void btnMeetings_Click(object sender, RoutedEventArgs e) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }


        private void btnFinishProject_Click(object sender, RoutedEventArgs e) {
            MessageBoxResult result = System.Windows.MessageBox.Show("Jeste li sigurni da želite završiti projekt?", "Završavanje projekta", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes) {

                using (var projectRepository = new ProjectRepository()) 
                {
                    ProjectService projectService = new ProjectService(projectRepository);
                    projectService.FinishProject(SelectedProject.Id);
                }

                try {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new ProjectManagementUserControl();
                } catch (Exception ex) {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }

        private void btnEditProject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new UpdateProjectUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
        /// <summary>
        /// <Author>Karlo Miloš</Author>
        /// </summary>
        private void btnDeleteProject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBoxResult result = System.Windows.MessageBox.Show("Jeste li sigurni da želite izbrisati projekt?", "Brisanje projekta", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                using (var projectRepository = new ProjectRepository()) 
                {
                    ProjectService projectService = new ProjectService(projectRepository);
                    projectService.DeleteProject(SelectedProject);
                }

                try
                {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new ProjectManagementUserControl();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }


        /// <summary>
        /// <Author>Karlo Miloš</Author>
        /// </summary>
        private void btnLeaveProject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBoxResult result = System.Windows.MessageBox.Show("Jeste li sigurni da želite napustiti projekt?", "Napuštanje projekta", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                var teamMember = new TeamMember
                {
                    UserId = Authenticator.LoggedInUser.Id,
                    ProjectId = SelectedProject.Id
                };
                
                using (var teamMemberRepository = new TeamMemberRepository()) 
                {
                    TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                    teamMemberService.RemoveTeamMember(teamMember);
                }
                
                try
                {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new ProjectManagementUserControl();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}