using BusinessLogicLayer;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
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
            DatePicker datePicker = sender as DatePicker;
            if (datePicker != null) {
                datePicker.BlackoutDates.Add(new CalendarDateRange(
                    new DateTime(1, 1, 1),
                    DateTime.Today.AddDays(-1)));
            }
        }
        private void btnCreateProject_Click(object sender, RoutedEventArgs e) {
            try {
                ValidateProjectData();
            }
            catch(ValidationException ex) {
                lblExceptionMessage.Content = ex.Info;
                return;
            }

            Project project = new Project {
                Name= txtName.Text,
                Description= txtDescription.Text,
                Budget = decimal.Parse(txtBudget.Text),
                Deadline = dpDeadline.SelectedDate.Value.Date,
                StartDate = DateTime.Now.Date
            };

            ProjectRoleService projectRoleService = new ProjectRoleService();
            TeamMember projectLeader = new TeamMember {
                InviteAccepted = true,
                User = Authenticator.LoggedInUser,
                ProjectRole = projectRoleService.GetProjectLeaderRole()
            };
            project.TeamMembers.Add(projectLeader);

            ProjectService projectService = new ProjectService();

            projectService.AddProject(project);
           
            ChangeScreen();
        }

        private void ValidateProjectData() {
            bool dataEntered = true;

            if (txtName.Text == "")
                dataEntered = false;    
            else if (txtBudget.Text == "")
                dataEntered = false;
            else if (dpDeadline.SelectedDate == null) 
                dataEntered = false;

            if (!dataEntered) {
                throw new ValidationException("Niste unijeli sve potrebne podatke!");
            }  
        }

        private void txtBudget_PreviewTextInput(object sender, TextCompositionEventArgs e) {
            DecimalUpDown textBox = sender as DecimalUpDown;
            if (!char.IsDigit(e.Text, e.Text.Length - 1) && e.Text != ".") {
                e.Handled = true;
            } else if (e.Text == "." && textBox.Text.Contains(".")) {
                e.Handled = true;
            }
            string newText = textBox.Text.Insert(textBox.Text.Length, e.Text);

            if (decimal.TryParse(newText, out decimal newValue)) {
                if (newValue > textBox.Maximum) {
                    e.Handled = true;
                }
            } else {
                e.Handled = true;
            }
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
