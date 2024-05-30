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

        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateData())
            {
                if (IsTaskNameTaken(txtTaskName.Text)) {

                } else {
                    TaskPriority selectedTaskPriority = cmbPriority.SelectedItem as TaskPriority;
                    List<TeamMember> responsibleMembers = ltvResponsibleMembers.SelectedItems.Cast<TeamMember>().ToList();

                    var taskStatusService = new TaskStatusService();
                    EntitiesLayer.Task task = new EntitiesLayer.Task() {
                        ProjectId = SelectedProject.Id,
                        Name = txtTaskName.Text,
                        Description = txtDescription.Text,
                        Deadline = dtpDateTime.Value,
                        TaskStatusId = taskStatusService.GetNotStartedStatus().Id,
                        TaskPriorityId = selectedTaskPriority.Id
                    };

                    TaskService taskService = new TaskService();

                    foreach (var member in responsibleMembers) {
                        Assignee assignee = new Assignee() {
                            TeamMemberUserId = member.UserId,
                            TeamMemberProjectId = SelectedProject.Id
                        };
                        task.Assignees.Add(assignee);
                    }

                    taskService.AddTask(task);

                    ProjectDetailsUserControl projectDetailsUserControl = new ProjectDetailsUserControl(SelectedProject);
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = projectDetailsUserControl;
                }
            }
            else
            {
                lblWrongData.Visibility = Visibility.Visible;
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
                return false;
            }
            if(txtDescription.Text == "")
            {
                return false;
            }
            if(dtpDateTime.Value == null)
            {
                return false;
            }
            if(cmbPriority.SelectedItem == null)
            {
                return false;
            }
            if(ltvResponsibleMembers.SelectedItems.Count == 0)
            {
                return false;
            }

            return true;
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
