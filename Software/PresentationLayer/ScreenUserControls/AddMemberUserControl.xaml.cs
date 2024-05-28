using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using EmailTest;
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
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresentationLayer.ScreenUserControls
{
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
            var userService = new UserService();
            User user = userService.GetUserByUsername(txtUsername.Text);

            if (user == null || user.Username != txtUsername.Text) {
                ShowErrorMessage("Korisnik ne postoji!");
                return;
            }
            if (!user.OpenProfile) {
                ShowErrorMessage("Korisnik ne prima zahtjeve!");
                return;
            }
            if (isInvitationSent(user.Id, SelectedProject.Id)) {
                ShowErrorMessage("Korisnik je već pozvan!");
                return;
            }
            var teamMemberService = new TeamMemberService();
            teamMemberService.AddTeamMember(user, SelectedProject);
            ShowSuccessMessage("Zahtjev poslan!");
            SendEmail(user.Email, SelectedProject.Name);
        }

        private void ShowErrorMessage(string message) {
            lblMessage.Foreground = Brushes.DarkRed;
            lblMessage.Content = message;
        }

        private void ShowSuccessMessage(string message) {
            lblMessage.Foreground = Brushes.DarkGreen;
            lblMessage.Content = message;
        }

        private bool isInvitationSent(int userId, int projectId)
        {
            var teamMemberService = new TeamMemberService();
            TeamMember teamMember = teamMemberService.GetTeamMember(userId, projectId);
            if(teamMember != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void SendEmail(string email, string projectName)
        {
            ProjectTeamEmailContentGenerator registrationEmailContentGenerator = new ProjectTeamEmailContentGenerator(projectName);
            EmailSender emailSender = new EmailSender(registrationEmailContentGenerator);
            try
            {
                emailSender.SendEmail(email);
            }
            catch (EmailException ex)
            {
                MessageBox.Show(ex.Info, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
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
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "UserId").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "InviteAccepted").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectRoleId").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "Assignees").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "Attendees").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Visibility = Visibility.Hidden;

            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "User").DisplayIndex = 0;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectRole").DisplayIndex = 1;

            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "User").Header = "Korisničko ime";
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectRole").Header = "Uloga";

        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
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
