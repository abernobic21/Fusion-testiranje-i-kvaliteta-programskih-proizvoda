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
            var projectService = new ProjectService();
            dgProjects.ItemsSource = projectService.GetProjectsByUserId(Authenticator.LoggedInUser.Id);
            ChangeTaskDataGridColumnHeaders();
        }

        private void ShowFilteredProjects() {
            var projectRoleService = new ProjectRoleService();
            var leaderRole = projectRoleService.GetProjectLeaderRole();
            var projectService = new ProjectService();
            dgProjects.ItemsSource = projectService.GetProjectsByUserAndProjectRole(Authenticator.LoggedInUser.Id, leaderRole.Id);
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
            foreach (var header in headersToHide) {
                var column = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null) {
                    column.Visibility = Visibility.Hidden;
                }
            }
        }

        private void ChangeDateFormats() {
            var startDateColumn = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate") as DataGridTextColumn;
            if (startDateColumn != null) {
                var binding = startDateColumn.Binding as Binding;
                if (binding != null) {
                    binding.StringFormat = "dd.MM.yyyy";
                }
            }

            var deadlineColumn = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline") as DataGridTextColumn;
            if (deadlineColumn != null) {
                var binding = deadlineColumn.Binding as Binding;
                if (binding != null) {
                    binding.StringFormat = "dd.MM.yyyy";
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
                var column = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == index.Key);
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
                var column = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == mapping.Key);
                if (column != null) {
                    column.Header = mapping.Value;
                }
            }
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
