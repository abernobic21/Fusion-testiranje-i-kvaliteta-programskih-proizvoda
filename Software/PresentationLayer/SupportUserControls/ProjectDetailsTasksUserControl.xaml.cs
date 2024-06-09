using BusinessLogicLayer;
using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.ScreenUserControls;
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

namespace PresentationLayer.SupportUserControls {
    /// <summary>
    /// Interaction logic for ProjectDetailsTasksUserControl.xaml
    /// </summary>
    public partial class ProjectDetailsTasksUserControl : UserControl {
        private readonly Project SelectedProject;

        public ProjectDetailsTasksUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
            SetProjectRole();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            btnClearFilter.Content = new CancelButton();
            if (!ProjectAuthorizer.IsProjectLeader()) {
                btnDeleteTask.Visibility = Visibility.Collapsed;
                btnAddTask.Visibility = Visibility.Collapsed;
            }
            LoadTaskData();
        }

        private void SetProjectRole() {
            using (var teamMemberRepository = new TeamMemberRepository()) {
                var teamMemberService = new TeamMemberService(teamMemberRepository);
                int loggedInUserId = Authenticator.LoggedInUser.Id;
                ProjectAuthorizer.SetProjectRole(SelectedProject.Id, loggedInUserId, teamMemberService);
            }
        }

        private void LoadTaskData() {
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                cboTaskStatus.ItemsSource = taskStatusService.GetAll();

            }

            using (var taskRepository = new TaskRepository())
            {
                var taskService = new TaskService(taskRepository);
                dgTasks.ItemsSource = taskService.GetTasksByProjectId(SelectedProject.Id);
            }
            ChangeTaskDataGridColumnHeaders();
        }

        private void ChangeTaskDataGridColumnHeaders() {
            HideTaskHeaders();
            ChangeTaskHeadersIndexes();
            ChangeTaskDateFormats();
            RenameTaskHeaders();
        }

        private void HideTaskHeaders() {
            var headersToHide = new List<string> { "Id", "ProjectId", "TaskStatusId", "TaskPriorityId", "Assignees", "Project" };
            dgTasks.HideHeaders(headersToHide);
        }

        private void ChangeTaskHeadersIndexes() {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Name", 0 },
                { "StartDate", 1 },
                { "Deadline", 2 },
                { "FinishTime", 3 },
                { "TaskPriority", 4 },
                { "TaskStatus", 5 },
                { "Expenses", 6 },
            };
            dgTasks.ChangeHeaderIndexes(headerIndexes);
        }

        private void ChangeTaskDateFormats() {
            dgTasks.SetStandardDateFormat("StartDate");
            dgTasks.SetStandardDateTimeFormat("Deadline");
            dgTasks.SetStandardDateFormat("FinishTime");
        }

        private void RenameTaskHeaders() {
            var headerNames = new Dictionary<string, string>
                {
                { "Name", "Naziv" },
                { "Description", "Opis" },
                { "Deadline", "Rok" },
                { "Expenses", "Troškovi" },
                { "StartTime", "Vrijeme početka" },
                { "FinishTime", "Vrijeme Završetka" },
                { "TaskPriority", "Prioritet" },
                { "TaskStatus", "Status" }
            };
            dgTasks.RenameHeaders(headerNames);
        }

        private void btnOpenTask_Click(object sender, RoutedEventArgs e) {
            EntitiesLayer.Task selectedTask = dgTasks.SelectedItem as EntitiesLayer.Task;

            bool isLeader = ProjectAuthorizer.IsProjectLeader();
            if (isLeader && selectedTask != null) {
                try {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new TaskDetailProjectLeaderUserControl(selectedTask);
                } catch (Exception ex) {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            } else if (!isLeader && selectedTask != null) {
                try {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new TaskDetailsUserControl(selectedTask);
                } catch (Exception ex) {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }

        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnAddTask_Click(object sender, RoutedEventArgs e) {
            AddTaskUserControl addTaskUserControl = new AddTaskUserControl(SelectedProject);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            mainUserControl.contentControl.Content = addTaskUserControl;

        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnDeleteTask_Click(object sender, RoutedEventArgs e) {
            EntitiesLayer.Task task = dgTasks.SelectedItem as EntitiesLayer.Task;
            if (task != null) {
                using (var taskRepository = new TaskRepository())
                {
                    var taskService = new TaskService(taskRepository);
                    taskService.RemoveTask(task);
                }
                LoadTaskData();
            }
        }

        private void btnClearFilter_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) {

            chbShowMyTasks.IsChecked = false;
            LoadTaskData();
            btnClearFilter.Visibility = Visibility.Hidden;
        }

        private void FilterTasks() {
 
            EntitiesLayer.TaskStatus taskStatus = cboTaskStatus.SelectedItem as EntitiesLayer.TaskStatus;
            bool showUserTasks = chbShowMyTasks.IsChecked == true;

            using (var taskRepository = new TaskRepository())
            {
                var taskService = new TaskService(taskRepository);

                if (showUserTasks && taskStatus != null)
                {
                    dgTasks.ItemsSource = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(SelectedProject.Id, Authenticator.LoggedInUser.Id, taskStatus.Id);
                    ChangeTaskDataGridColumnHeaders();
                }
                else if (showUserTasks)
                {
                    dgTasks.ItemsSource = taskService.GetAllUserTasks(SelectedProject.Id, Authenticator.LoggedInUser.Id);
                    ChangeTaskDataGridColumnHeaders();
                }
                else if (taskStatus != null)
                {
                    dgTasks.ItemsSource = taskService.GetTasksByProjectIdAndTaskStatusId(SelectedProject.Id, taskStatus.Id);
                    ChangeTaskDataGridColumnHeaders();
                }
                else
                {
                    LoadTaskData();
                }
            }
            btnClearFilter.Visibility = taskStatus != null || showUserTasks ? Visibility.Visible : Visibility.Hidden;

        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        private void btnFilterTasks_Click(object sender, RoutedEventArgs e) {
            FilterTasks();
        }


        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void chbShowMyTasks_Checked(object sender, RoutedEventArgs e) {
            FilterTasks();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void chbShowMyTasks_Unchecked(object sender, RoutedEventArgs e) {
            FilterTasks();
        }
    }
}