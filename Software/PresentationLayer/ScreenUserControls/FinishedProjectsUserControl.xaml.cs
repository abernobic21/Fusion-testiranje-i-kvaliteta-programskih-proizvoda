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
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Id").Visibility = Visibility.Hidden;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Finished").Visibility = Visibility.Hidden;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Visibility = Visibility.Hidden;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Meetings").Visibility = Visibility.Hidden;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Tasks").Visibility = Visibility.Hidden;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "TeamMembers").Visibility = Visibility.Hidden;

            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").DisplayIndex = 0;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate").DisplayIndex = 1;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishDate").DisplayIndex = 2;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").DisplayIndex = 3;
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Budget").DisplayIndex = 4;

            var startDateColumn = dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate") as DataGridTextColumn;
            var binding = startDateColumn.Binding as Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var finishTimeColumn = dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishDate") as DataGridTextColumn;
            binding = finishTimeColumn.Binding as Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var deadlineColumn = dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline") as DataGridTextColumn;
            binding = deadlineColumn.Binding as Binding;
            binding.StringFormat = "dd.MM.yyyy";

            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate").Header = "Datum početka";
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishDate").Header = "Datum završetka ";
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").Header = "Rok";
            dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Budget").Header = "Budžet";
        }
    }
}
