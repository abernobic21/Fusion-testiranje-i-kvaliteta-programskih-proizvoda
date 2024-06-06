using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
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
    /// Interaction logic for UpdateProjectUserControl.xaml
    /// <Author>Karlo Miloš</Author>
    /// </summary>
    public partial class UpdateProjectUserControl : UserControl {
        private Project SelectedProject;
        public UpdateProjectUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            txtName.Text = SelectedProject.Name;
            txtDescription.Text = SelectedProject.Description;
            txtBudget.Text = SelectedProject.Budget.ToString();
            btnBack.Content = new BackButton();
        }
        private void btnUpdateProject_Click(object sender, RoutedEventArgs e) {
            try {
                ValidateProjectData();
            } catch (ValidationException ex) {
                lblExceptionMessage.Content = ex.Info;
                return;
            }
            Project updatedProject = BuildUpdatedProject();

            using (var projectRepository = new ProjectRepository()) 
            {
                ProjectService projectService = new ProjectService(projectRepository);
                projectService.UpdateProject(updatedProject);
            }

            ChangeSelectedProjectData(updatedProject);
            Return();
        }

        private Project BuildUpdatedProject() {
            return new Project {
                Id = SelectedProject.Id,
                Name = txtName.Text,
                Description = txtDescription.Text,
                Budget = decimal.Parse(txtBudget.Text),
            };
        }

        private void ChangeSelectedProjectData(Project updatedProject) {
            SelectedProject.Name = updatedProject.Name;
            SelectedProject.Description = updatedProject.Description;
            SelectedProject.Budget = updatedProject.Budget;
        }

        private void txtBudget_PreviewTextInput(object sender, TextCompositionEventArgs e) {
            if (sender is DecimalUpDown textBox && (IsInvalidInput(e, textBox) || ExceedsMaxValue(e, textBox))) {
                e.Handled = true;
            }
        }

        private void ValidateProjectData() {
            if (txtName.Text == "" || txtBudget.Text == "") {
                throw new ValidationException("Niste unijeli sve potrebne podatke!");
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

        private void Return() {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
            Return();
        }
    }
}
