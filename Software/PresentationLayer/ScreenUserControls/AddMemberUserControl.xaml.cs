using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EmailTest;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for AddMemberUserControl.xaml
    /// <Author> Gabriel Vesel </Author>
    /// </summary>
    public partial class AddMemberUserControl : UserControl
    {
        private Project SelectedProject;
        public AddMemberUserControl(Project selectedProject)
        {
            InitializeComponent();
            SelectedProject = selectedProject;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAllTeamMembers();
            btnBack.Content = new BackButton();
        }

        private void btnAddMember_Click(object sender, RoutedEventArgs e) {
            User user;
            using (var userRepository = new UserRepository()) {
                var userService = new UserService(userRepository);
                user = userService.GetUserByUsername(txtUsername.Text);
            }

            if (!ValidateUser(user)) {
                return;
            }

            using (var teamMemberRepository = new TeamMemberRepository()) {
                var teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMemberService.AddTeamMember(user, SelectedProject);
            }

            ShowSuccessMessage("Zahtjev poslan!");
            SendEmail(user.Email, SelectedProject.Name);
        }

        private void ShowErrorMessage(string message)
        {
            lblMessage.Foreground = Brushes.DarkRed;
            lblMessage.Content = message;
        }

        private void ShowSuccessMessage(string message)
        {
            lblMessage.Foreground = Brushes.DarkGreen;
            lblMessage.Content = message;
        }

        private bool isInvitationSent(int userId, int projectId) {
            TeamMember teamMember;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                var teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMember = teamMemberService.GetTeamMember(userId, projectId);
            }
            if (teamMember != null)
            {
                return true;
            }
            return false;
        }

        private void SendEmail(string email, string projectName)
        {
            ProjectTeamEmailContentGenerator projectTeamEmailContentGenerator = new ProjectTeamEmailContentGenerator(projectName);
            EmailSender emailSender = new EmailSender(projectTeamEmailContentGenerator);
            try
            {
                emailSender.SendEmail(email);
            }
            catch (EmailException ex)
            {
                MessageBox.Show(ex.Info, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAllTeamMembers() {
            using (var teamMemberRepository = new TeamMemberRepository()) 
            {
                var teamMemberService = new TeamMemberService(teamMemberRepository);
                dgTeamMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
            }
            ChangeTeamMembersDataGridColumnHeaders();
        }

        private void ChangeTeamMembersDataGridColumnHeaders()
        {

            HideHeaders();
            ChangeHeadersIndexes();
            RenameHeaders();
        }

        private void HideHeaders()
        {
            var headersToHide = new List<string> { "UserId", "ProjectId", "InviteAccepted", "ProjectRoleId", "Assignees", "Attendees", "Project" };
            dgTeamMembers.HideHeaders(headersToHide);
        }

        private void ChangeHeadersIndexes()
        {
            var headerIndexes = new Dictionary<string, int>
            {
                { "User", 0 },
                { "ProjectRole", 1 }
            };
            dgTeamMembers.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameHeaders()
        {
            var headerNames = new Dictionary<string, string>
{
                { "User", "Korisničko ime" },
                { "ProjectRole", "Uloga" }
            };
            dgTeamMembers.RenameHeaders(headerNames);
        }

        private bool ValidateUser(User user) {
            if (user == null || user.Username != txtUsername.Text) {
                ShowErrorMessage("Korisnik ne postoji!");
                return false;
            }
            if (!user.OpenProfile) {
                ShowErrorMessage("Korisnik ne prima zahtjeve!");
                return false;
            }
            if (isInvitationSent(user.Id, SelectedProject.Id)) {
                ShowErrorMessage("Korisnik je već pozvan!");
                return false;
            }
            return true;
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
            try
            {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


    }
}
