using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayer.ScreenUserControls {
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
            Project project = dgInvitations.SelectedItem as Project;
            if(project != null)
            {
                var user = Authenticator.LoggedInUser;
                using (var teamMemberRepository = new TeamMemberRepository())     
                {
                    TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                    teamMemberService.AcceptInvitation(user.Id, project.Id);
                }
                RefreshUI();
            }
        }

        private void btnRejectInvitation_Click(object sender, RoutedEventArgs e)
        {
            Project project = dgInvitations.SelectedItem as Project;
            if (project != null)
            {
                var user = Authenticator.LoggedInUser;
                using (var teamMemberRepository = new TeamMemberRepository()) 
                {
                    TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                    teamMemberService.RejectInvitation(user.Id, project.Id);
                }
                RefreshUI();
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshUI();

        }

        private void RefreshUI()
        {
            List<Project> invitations;
            var user = Authenticator.LoggedInUser;

            using (var projectRepository = new ProjectRepository()) 
            {
                ProjectService projectService = new ProjectService(projectRepository);
                invitations = projectService.GetAllInvitations(user.Id);

            }
            dgInvitations.ItemsSource = invitations;
            ChangeInvitationGridColumnHeaders();
        }

        private void ChangeInvitationGridColumnHeaders()
        {
            HideHeaders();
            ChangeDateFormats();
            ChangeHeadersIndexes();
            RenameHeaders();
        }

        private void HideHeaders() {
            var headersToHide = new List<string> { "Id", "Description", "Finished", "FinishDate", "Meetings", "Tasks", "TeamMembers" };
            dgInvitations.HideHeaders(headersToHide);
        }

        private void ChangeHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Name", 0 },
                { "StartDate", 1 },
                { "Deadline", 2 },
                { "Budget", 3 }
            };
            dgInvitations.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameHeaders() {
            var headerNames = new Dictionary<string, string>
            {
                { "Name", "Naziv" },
                { "StartDate", "Datum početka" },
                { "Deadline", "Rok" },
                { "Budget", "Budžet" }
            };
            dgInvitations.RenameHeaders(headerNames);
        }

        private void ChangeDateFormats() {
            dgInvitations.SetStandardDateFormat("StartDate");
            dgInvitations.SetStandardDateFormat("Deadline");
        }
    }
}
