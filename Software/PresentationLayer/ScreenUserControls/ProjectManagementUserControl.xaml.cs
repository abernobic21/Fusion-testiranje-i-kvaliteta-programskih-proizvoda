using BusinessLogicLayer;
using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for ProjectManagementUserControl.xaml
    /// <Author>Karlo Miloš</Author>
    /// </summary>
    public partial class ProjectManagementUserControl : UserControl {
        public ProjectManagementUserControl() {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            ProjectAuthorizer.ResetProjectRole();
            ShowAllProjects();
        }


        private void btnOpenProject_Click(object sender, RoutedEventArgs e) {
            var selectedProject = dgProjects.SelectedItem as Project;
            if (selectedProject == null)
                return;
            ChangeScreen(new ProjectDetailsUserControl(selectedProject));
        }

        private void btnCreateProject_Click(object sender, RoutedEventArgs e) {
            ChangeScreen(new CreateProjectUserControl());
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e) {
            ShowFilteredProjects();
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e) {
            ShowAllProjects();
        }

        private void ShowAllProjects() {
            
            using (var projectRepository = new ProjectRepository()) 
            {
                ProjectService projectService = new ProjectService(projectRepository);
                dgProjects.ItemsSource = projectService.GetProjectsByUserId(Authenticator.LoggedInUser.Id);
            }
            ChangeTaskDataGridColumnHeaders();
        }

        private void ShowFilteredProjects() {
            ProjectRole projectLeaderRole;
            
            using (var projectRoleRepository = new ProjectRoleRepository()) 
            {
                ProjectRoleService projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectLeaderRole = projectRoleService.GetProjectLeaderRole();
            }

            using (var projectRepository = new ProjectRepository()) 
            {
                ProjectService projectService = new ProjectService(projectRepository);
                dgProjects.ItemsSource = projectService.GetProjectsByUserAndProjectRole(Authenticator.LoggedInUser.Id, projectLeaderRole.Id);
            }

            ChangeTaskDataGridColumnHeaders();
        }

        private void ChangeTaskDataGridColumnHeaders() {
            HideHeaders();
            ChangeDateFormats();
            ChangeHeadersIndexes();
            RenameHeaders();

        }

        private void HideHeaders() {
            var headersToHide = new List<string> { "Id", "Description", "Finished", "FinishDate", "Meetings", "Tasks", "TeamMembers" };
            dgProjects.HideHeaders(headersToHide);
        }

        private void ChangeHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Name", 0 },
                { "StartDate", 1 },
                { "Deadline", 2 },
                { "Budget", 3 }
            };
            dgProjects.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameHeaders() {
            var headerNames = new Dictionary<string, string>
            {
                { "Name", "Naziv" },
                { "StartDate", "Datum početka" },
                { "Deadline", "Rok" },
                { "Budget", "Budžet" }
            };
            dgProjects.RenameHeaders(headerNames);
        }

        private void ChangeDateFormats() {
            dgProjects.SetStandardDateFormat("StartDate");
            dgProjects.SetStandardDateFormat("Deadline");
        }

        private void ChangeScreen(UserControl userControl) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = userControl;
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
    }
}
