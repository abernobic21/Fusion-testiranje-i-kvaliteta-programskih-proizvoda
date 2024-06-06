using BusinessLogicLayer;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Xceed.Wpf.Toolkit;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for CreateProjectUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>    

    public partial class CreateProjectUserControl : UserControl {
        public CreateProjectUserControl() {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            txtBudget.Text = 0.ToString();
            btnBack.Content = new BackButton();
        }
        private void dpDeadline_Loaded(object sender, RoutedEventArgs e) {
            if (!(sender is DatePicker datePicker)) {
                return;
            }
            DateTime minDate = new DateTime(1, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime maxDate = DateTime.SpecifyKind(DateTime.Today.AddDays(-1), DateTimeKind.Utc);
            datePicker.BlackoutDates.Add(new CalendarDateRange(minDate, maxDate));
        }
        private void btnCreateProject_Click(object sender, RoutedEventArgs e) {
            try {
                ValidateProjectData();
            }
            catch(ValidationException ex) {
                lblExceptionMessage.Content = ex.Info;
                return;
            }
            CreateProject();
        }

        private void CreateProject() {
            TeamMember projectLeader = BuildProjectLeader();
            Project project = BuildProject();
            project.TeamMembers.Add(projectLeader);

            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                projectService.AddProject(project);
            }

            ChangeScreen();
        }

        private Project BuildProject() {
            return new Project {
                Name = txtName.Text,
                Description = txtDescription.Text,
                Budget = decimal.Parse(txtBudget.Text),
                Deadline = dpDeadline.SelectedDate.Value.Date,
                StartDate = DateTime.Now.Date
            };
        }
        private TeamMember BuildProjectLeader() {
            ProjectRole projectLeaderRole;
            
            using (var projectRoleRepository = new ProjectRoleRepository()) 
            {
                ProjectRoleService projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectLeaderRole = projectRoleService.GetProjectLeaderRole();
            }

            return new TeamMember {
                InviteAccepted = true,
                User = Authenticator.LoggedInUser,
                ProjectRole = projectLeaderRole,
            };
        }

        private void ValidateProjectData() {
            if (txtName.Text == "" || txtBudget.Text == "" || dpDeadline.SelectedDate == null) {
                throw new ValidationException("Niste unijeli sve potrebne podatke!");
            }
        }

        private void txtBudget_PreviewTextInput(object sender, TextCompositionEventArgs e) {
            if (sender is DecimalUpDown textBox && (IsInvalidInput(e, textBox) || ExceedsMaxValue(e, textBox))) {
                e.Handled = true;
            }
        }

        private bool IsInvalidInput(TextCompositionEventArgs e, DecimalUpDown textBox) {
            if (!char.IsDigit(e.Text, e.Text.Length - 1) && e.Text != ".") {
                return true;
            }
            if (e.Text == "." && textBox.Text.Contains(".")) {
                return true;
            }
            return false;
        }

        private bool ExceedsMaxValue(TextCompositionEventArgs e, DecimalUpDown textBox) {
            string newText = textBox.Text.Insert(textBox.Text.Length, e.Text);
            if (TryParseDecimal(newText, out decimal newValue)) {
                return newValue > textBox.Maximum;
            }
            return true;
        }

        private bool TryParseDecimal(string text, out decimal value) {
            return decimal.TryParse(text, out value);
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ChangeScreen();
        }

        private void ChangeScreen() {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectManagementUserControl();
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
    }
}
