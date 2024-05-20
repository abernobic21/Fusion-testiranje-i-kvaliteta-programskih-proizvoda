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

            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(selectedProject);
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCreateProject_Click(object sender, RoutedEventArgs e) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new CreateProjectUserControl();
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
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
            dgProjects.Columns.SingleOrDefault(c=>c.Header.ToString()=="Id").Visibility = Visibility.Hidden;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Visibility = Visibility.Hidden;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Finished").Visibility = Visibility.Hidden;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishDate").Visibility = Visibility.Hidden;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Meetings").Visibility = Visibility.Hidden;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Tasks").Visibility = Visibility.Hidden;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "TeamMembers").Visibility = Visibility.Hidden;

            var startDateColumn = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate") as DataGridTextColumn;      
            var binding = startDateColumn.Binding as Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var deadlineColumn = dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline") as DataGridTextColumn;
            binding = deadlineColumn.Binding as Binding;
            binding.StringFormat = "dd.MM.yyyy";

            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").DisplayIndex = 0;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate").DisplayIndex =1;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").DisplayIndex = 2;
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Budget").DisplayIndex = 3;

            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate").Header = "Datum početka";
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").Header = "Rok";
            dgProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "Budget").Header = "Budžet";

        }
    }
}
