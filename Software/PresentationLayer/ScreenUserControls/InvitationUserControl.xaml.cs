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
            HideHeaders();
            ChangeDateFormats();
            ChangeHeadersIndexes();
            RenameHeaders();
        }

        private void HideHeaders() {
            var headersToHide = new List<string> { "Id", "Description", "Finished", "FinishDate", "Meetings", "Tasks", "TeamMembers" };
            foreach (var header in headersToHide) {
                var column = dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null) {
                    column.Visibility = Visibility.Hidden;
                }
            }
        }

        private void ChangeDateFormats() {
            var dateHeaders = new List<string> { "StartDate", "Deadline" };
            foreach (var header in dateHeaders) {
                var column = dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == header) as DataGridTextColumn;
                if (column != null) {
                    var binding = column.Binding as Binding;
                    if (binding != null) {
                        binding.StringFormat = "dd.MM.yyyy";
                    }
                }
            }
        }

        private void ChangeHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int> {
                { "Name", 0 },
                { "StartDate", 1 },
                { "Deadline", 2 },
                { "Budget", 3 }
            };
            foreach (var index in headerIndexes) {
                var column = dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == index.Key);
                if (column != null) {
                    column.DisplayIndex = index.Value;
                }
            }
        }
        private void RenameHeaders() {
            var headerMappings = new Dictionary<string, string> {
                { "Name", "Naziv" },
                { "StartDate", "Datum početka" },
                { "Deadline", "Rok" },
                { "Budget", "Budžet" }
            };
            foreach (var mapping in headerMappings) {
                var column = dgInvitations.Columns.SingleOrDefault(c => c.Header.ToString() == mapping.Key);
                if (column != null) {
                    column.Header = mapping.Value;
                }
            }
        }
    }
}
