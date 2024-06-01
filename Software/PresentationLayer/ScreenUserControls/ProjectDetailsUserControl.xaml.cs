using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Forms;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using SaveFileDialog = System.Windows.Forms.SaveFileDialog;
using BusinessLogicLayer.PDF_generation;
using System.Linq;
using PresentationLayer.UserControls;
using BusinessLogicLayer.Exceptions;
using System.Threading.Tasks;
using Task = EntitiesLayer.Task;
using TaskStatus = EntitiesLayer.TaskStatus;
using BusinessLogicLayer.Authorization;
using System.Collections.Generic;
using PresentationLayer.SupportUserControls;

namespace PresentationLayer.ScreenUserControls {

    public partial class ProjectDetailsUserControl : System.Windows.Controls.UserControl
    {
        private Project SelectedProject;
        public ProjectDetailsUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
            ProjectAuthorizer.SetProjectRole(selectedProject.Id);
            tasksControl.Content = new ProjectDetailsTasksUserControl(selectedProject);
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
            var teamMemberService = new TeamMemberService();
            dgTeamMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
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
            ProjectRoleService projectRole = new ProjectRoleService();
            var projectLeaderRole = projectRole.GetProjectLeaderRole(); 
            if(selectedMember != null && selectedMember.ProjectRole.Id != projectLeaderRole.Id)
            {
                lblMemberDeletionWarning.Visibility = Visibility.Collapsed;
                var teamMemberService = new TeamMemberService();
                teamMemberService.RemoveTeamMember(selectedMember);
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
                PdfGenerator pdfGenerator = new PdfGenerator(new ProjectReportPdfContentGenerator(SelectedProject));
                try
                {

                    System.Threading.Tasks.Task.Run(() =>
                    {
                        pdfGenerator.GeneratePdf(selectedPath);
                    }); 
                }
                catch(PdfGenerationException ex)
                {
                    System.Windows.MessageBox.Show(ex.Info, "Greška kod generiranja PDF izvještaja", MessageBoxButton.OK, MessageBoxImage.Error);
                }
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
                var projectService = new ProjectService();
                projectService.FinishProject(SelectedProject.Id);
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
                var projectService = new ProjectService();
                projectService.DeleteProject(SelectedProject);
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
                var teamMemberService = new TeamMemberService();
                var teamMember = new TeamMember
                {
                    UserId = Authenticator.LoggedInUser.Id,
                    ProjectId = SelectedProject.Id
                };
                teamMemberService.RemoveTeamMember(teamMember);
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