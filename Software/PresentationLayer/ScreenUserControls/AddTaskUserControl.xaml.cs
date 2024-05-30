using BusinessLogicLayer.Services;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Interaction logic for AddTaskUserControl.xaml
    /// <Author> Gabriel Vesel </Author>
    /// </summary>
    public partial class AddTaskUserControl : UserControl
    {
        private Project SelectedProject;
        public AddTaskUserControl(Project selectedProject)
        {
            InitializeComponent();
            SelectedProject = selectedProject;
        }

        private void btnAddTask_Click(object sender, RoutedEventArgs e) {
            if (ValidateData()) {

                TaskPriority selectedTaskPriority = cmbPriority.SelectedItem as TaskPriority;

                var taskStatusService = new TaskStatusService();
                Task task = new EntitiesLayer.Task() {
                    ProjectId = SelectedProject.Id,
                    Name = txtTaskName.Text,
                    Description = txtDescription.Text,
                    Deadline = dtpDateTime.Value,
                    TaskStatusId = taskStatusService.GetNotStartedStatus().Id,
                    TaskPriorityId = selectedTaskPriority.Id
                };

                AddResponsibleMembersToTask(task);

                TaskService taskService = new TaskService();
                taskService.AddTask(task);

                OpenProjectDetailsUserControl();
            }
        }

        private void OpenProjectDetailsUserControl() {
            ProjectDetailsUserControl projectDetailsUserControl = new ProjectDetailsUserControl(SelectedProject);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            mainUserControl.contentControl.Content = projectDetailsUserControl;
        }

        private void AddResponsibleMembersToTask(Task task) {
            List<TeamMember> responsibleMembers = ltvResponsibleMembers.SelectedItems.Cast<TeamMember>().ToList();
            foreach (var member in responsibleMembers) {
                Assignee assignee = new Assignee() {
                    TeamMemberUserId = member.UserId,
                    TeamMemberProjectId = SelectedProject.Id
                };
                task.Assignees.Add(assignee);
            }
        }

        private bool IsTaskNameTaken(string taskName) {
            TaskService taskService = new TaskService();

            if (taskService.GetTaskByProjectIdAndName(SelectedProject.Id, taskName) != null) {
                return true;
            } else {
                return false;
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            cmbPriority.ItemsSource = GetTaskPriorities();
            TeamMemberService teamMemberService = new TeamMemberService();
            ltvResponsibleMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
            dtpDateTime.Minimum = DateTime.Now;
            btnBack.Content = new BackButton();
        }

        
        private List<TaskPriority> GetTaskPriorities()
        {
            TaskPriorityService taskPriorityService = new TaskPriorityService();
            return taskPriorityService.GetTaskPriorities();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ProjectDetailsUserControl projectDetailsUserControl = new ProjectDetailsUserControl(SelectedProject);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            mainUserControl.contentControl.Content = projectDetailsUserControl;
        }

        private bool ValidateData()
        {
            if(txtTaskName.Text == "")
            {
                ShowWarning("Unesite naziv zadatka!");
                return false;
            }
            if(txtDescription.Text == "")
            {
                ShowWarning("Unesite opis zadatka!");
                return false;
            }
            if(dtpDateTime.Value == null)
            {
                ShowWarning("Unesite rok završetka!");
                return false;
            }
            if(cmbPriority.SelectedItem == null)
            {
                ShowWarning("Unesite prioritet zadatka!");
                return false;
            }
            if(ltvResponsibleMembers.SelectedItems.Count == 0)
            {
                ShowWarning("Unesite zadužene članove!");
                return false;
            }
            if (IsTaskNameTaken(txtTaskName.Text)) {
                ShowWarning("Naziv zadatka već postoji u projektu!");
                return false;
            }

            return true;
        }

        private void ShowWarning(string message) {
            lblWarning.Content = message;
            lblWarning.Visibility = Visibility.Visible;
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;

                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
