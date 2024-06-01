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

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for FinishedProjectsUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class FinishedProjectsUserControl : UserControl {
        public FinishedProjectsUserControl() {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            ProjectRoleService projectRoleService = new ProjectRoleService();
            ProjectRole leaderProjectRole = projectRoleService.GetProjectLeaderRole();
            ProjectService projectService = new ProjectService();
            dgFinishedProjects.ItemsSource = projectService.GetFinishedProjectsByUserIdAndProjectRoleId(Authenticator.LoggedInUser.Id, leaderProjectRole.Id);
            ChangeFinishedMeetingsHeader();
        }

        private void btnOpenFinishedProject_Click(object sender, RoutedEventArgs e) {
            Project selectedProject = dgFinishedProjects.SelectedItem as Project;
            if (selectedProject != null) {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                try {
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new FinishedProjectDetailsUserControl(selectedProject);
                } catch (Exception ex) {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void ChangeFinishedMeetingsHeader() {
            HideFinishedProjectsHeaders();
            ChangeFinishedProjectsDateFormats();
            ChangeFinishedProjectsHeadersIndexes();
            RenameFinishedProjectsHeaders();
        }

        private void HideFinishedProjectsHeaders() {
            var headersToHide = new List<string> { "Id", "Finished", "Description", "Meetings", "Tasks", "TeamMembers" };
            dgFinishedProjects.HideHeaders(headersToHide);
        }

        private void ChangeFinishedProjectsHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Name", 0 },
                { "StartDate", 1 },
                { "FinishDate", 2 },
                { "Deadline", 3 },
                { "Budget", 4 }
            };
            dgFinishedProjects.ChangeHeaderIndexes(headerIndexes);
        }

        private void RenameFinishedProjectsHeaders() {
            var headerNames = new Dictionary<string, string>
            {
                { "Name", "Naziv" },
                { "StartDate", "Datum početka" },
                { "FinishDate", "Datum završetka" },
                { "Deadline", "Rok" },
                { "Budget", "Budžet" }
            };
            dgFinishedProjects.RenameHeaders(headerNames);
        }

        private void ChangeFinishedProjectsDateFormats() {
            dgFinishedProjects.SetStandardDateFormat("StartDate");
            dgFinishedProjects.SetStandardDateFormat("FinishDate");
            dgFinishedProjects.SetStandardDateFormat("Deadline");
        }

    }
}
