using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using EntitiesLayer;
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
    /// Interaction logic for InvitationUserControl.xaml
    /// </summary>
    public partial class InvitationUserControl : UserControl
    {
        public InvitationUserControl()
        {
            InitializeComponent();
        }

        private void btnAcceptInvitation_Click(object sender, RoutedEventArgs e)
        {
            var teamMemberService = new TeamMemberService();
            Project project = dgInvitations.SelectedItem as Project;
            if(project != null)
            {
                var user = Authenticator.LoggedInUser;
                teamMemberService.AcceptInvitation(user.Id, project.Id);
                RefreshUI();
            }
        }

        private void btnRejectInvitation_Click(object sender, RoutedEventArgs e)
        {
            var teamMemberService = new TeamMemberService();
            Project project = dgInvitations.SelectedItem as Project;
            if (project != null)
            {
                var user = Authenticator.LoggedInUser;
                teamMemberService.RejectInvitation(user.Id, project.Id);
                RefreshUI();
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshUI();

        }

        private void RefreshUI()
        {
            var projectService = new ProjectService();
            var user = Authenticator.LoggedInUser;
            List<Project> invitations = projectService.GetAllInvitations(user.Id);
            dgInvitations.ItemsSource = invitations;
            ChangeInvitationGridColumnHeaders();
        }

        private void ChangeInvitationGridColumnHeaders()
        {
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Id").Visibility = Visibility.Hidden;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Visibility = Visibility.Hidden;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Finished").Visibility = Visibility.Hidden;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishDate").Visibility = Visibility.Hidden;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Meetings").Visibility = Visibility.Hidden;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Tasks").Visibility = Visibility.Hidden;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "TeamMembers").Visibility = Visibility.Hidden;

            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").DisplayIndex = 0;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate").DisplayIndex = 1;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").DisplayIndex = 2;
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Budget").DisplayIndex = 3;

            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate").Header = "Datum početka";
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").Header = "Rok";
            dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == "Budget").Header = "Budžet";
        }

    }
}
