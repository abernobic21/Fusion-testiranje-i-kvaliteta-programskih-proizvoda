using BusinessLogicLayer.Services;
using BusinessLogicLayer;
using EntitiesLayer;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PresentationLayer.UserControls;
using Xceed.Wpf.Toolkit;
using System.Collections.Generic;
using BusinessLogicLayer.Authorization;
using DataAccessLayer.EntitiyRepositories;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for TaskDetailProjectLeaderUserControl.xaml
    /// <Author> Nino Lončar, Gabriel Vesel prilagodio za project leader-a </Author>
    /// </summary>
    public partial class TaskDetailProjectLeaderUserControl : UserControl
    {
        private Task SelectedTask;
        public TaskDetailProjectLeaderUserControl(Task selectedTask)
        {
            InitializeComponent();
            SelectedTask = selectedTask;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            txtDeadline.Text = SelectedTask.Deadline.ToString();
            txtTaskPriority.Text = SelectedTask.TaskPriority.Name;
            txtTaskStatus.Text = SelectedTask.TaskStatus.Name;
            txtTaskDescription.Text = SelectedTask.Description;
            lblTaskName.Content = SelectedTask.Name;
            decCost.Value = 0;
            btnBack.Content = new BackButton();

            LoadComments();
            LoadAssignees();
            CheckTaskStatus();
        }

        private void LoadAssignees()
        {
            using( var assigneeRepository = new AssigneeRepository()) {
                var assigneeService = new AssigneeService(assigneeRepository);

                dgAssignees.ItemsSource = assigneeService.GetAssigneesAsViewsByTaskId(SelectedTask.Id);
            }
            

            var headerNames = new System.Collections.Generic.Dictionary<string, string> {
                { "Username", "Korisničko ime" },
                { "ProjectRole", "Uloga" }
            };

            dgAssignees.RenameHeaders(headerNames);

        }

        private void LoadComments()
        {
            using(var progressCommentRepository = new ProgressCommentRepository())
            {
				var progressCommentService = new ProgressCommentService(progressCommentRepository);
				dgComments.ItemsSource = progressCommentService.GetAllCommentsByTaskId(SelectedTask.Id);
			}


            var headerIndexes = new Dictionary<string, int> {
                { "Username", 0 },
                { "Date", 1 },
                { "Comment", 2 }
            };

            dgComments.ChangeHeaderIndexes(headerIndexes);

            var headerNames = new Dictionary<string, string> {
                { "Username", "Korisničko ime" },
                { "Date", "Datum" },
                { "Comment", "Komentar" }
            };

            dgComments.RenameHeaders(headerNames);

        }

        private bool CheckAuthorization()
        {
            bool userIsAssignee;

			using (var assigneeRepository = new AssigneeRepository())
            {
                var assigneeService = new AssigneeService(assigneeRepository);
				var taskAuthorizer = new TaskAuthorizer(assigneeService);
				userIsAssignee = taskAuthorizer.CheckIfUserIsAssignee(Authenticator.LoggedInUser.Id,SelectedTask.Id);
			}


            return userIsAssignee;
        }

        private void CheckTaskStatus() {
            string status = SelectedTask.TaskStatus.Name.ToLower();
            bool isAssignee = CheckAuthorization();

            switch (status) {
                case "nije započet":

                    HideComments();
                    if (isAssignee) {
                        ShowStartButton();
                    } else {
                        ShowFinishButton();
                        HideComments();
                    }
                    break;
                case "u tijeku":
                    if (!isAssignee)
                        HideComments();
                    ShowFinishButton();
                    break;
                case "čeka pregled":
                    if (!isAssignee)
                        HideComments();
                    ShowReturnForReworkButton();
                    break;
                case "završen":
                    HideComments();
                    HideCost();
                    HideFinnishButton();
                    break;
            }
        }

        private void ShowComments() {
            txtComment.Visibility = Visibility.Visible;
            btnAddComment.Visibility = Visibility.Visible;
            lblComment.Visibility = Visibility.Visible;
        }
        private void HideComments() {
            txtComment.Visibility = Visibility.Hidden;
            btnAddComment.Visibility = Visibility.Hidden;
            lblComment.Visibility = Visibility.Hidden;
        }
        private void HideCost() {
            lblCost.Visibility = Visibility.Collapsed;
            decCost.Visibility = Visibility.Collapsed;
        }
        private void ShowFinishButton() {
            btnFinishTask.Margin = new Thickness(20, 0, 50, 0);
        }
        private void HideFinnishButton() {
            btnFinishTask.Visibility = Visibility.Collapsed;
        }
        private void ShowStartButton() {
            btnStartTask.Visibility = Visibility.Visible;
        }
        private void ShowReturnForReworkButton() {
            btnReturnForRework.Visibility = Visibility.Visible;
            btnReturnForRework.Margin = new Thickness(20, 0, 50, 0);
        }
        private void HideReturnForReworkButton() {
            btnReturnForRework.Visibility = Visibility.Collapsed;
        }

        private void HideStartButton() {
            btnStartTask.Visibility = Visibility.Hidden;
        }



        private void btnAddComment_Click(object sender, RoutedEventArgs e)
        {
            if (txtComment.Text.Length > 0)
            {
                ProgressComment progressComment = new ProgressComment
                {
                    AssigneeTaskId = SelectedTask.Id,
                    AssigneeTeamMemberProjectId = SelectedTask.ProjectId,
                    AssigneeTeamMemberUserId = Authenticator.LoggedInUser.Id,
                    Date = DateTime.Now,
                    Comment = txtComment.Text
                };

                txtComment.Text = "";
                using (var progressCommentRepository = new ProgressCommentRepository())
                {
                    var progressCommentService = new ProgressCommentService(progressCommentRepository);
                    progressCommentService.AddProgressComment(progressComment);
                }
                LoadComments();
            }
        }


        /// <summary>
        /// <Author> Gabriel Vesel </Author>
        /// </summary>
        private void btnFinishTask_Click(object sender, RoutedEventArgs e) {
            decimal cost = (decimal)decCost.Value;
            TaskStatus finishedStatus;

            using ( var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);
               
                finishedStatus = taskStatusService.GetFinishedStatus();
            }

            SelectedTask.TaskStatusId = finishedStatus.Id;
            SelectedTask.Expenses = cost;
            SelectedTask.FinishTime = DateTime.Now;

            if (SelectedTask.StartTime == null) {
                SelectedTask.StartTime = DateTime.Now;
            }

            txtTaskStatus.Text = finishedStatus.Name;
            using (var taskRepository = new TaskRepository())
            { 
                var taskService = new TaskService(taskRepository);
                taskService.Update(SelectedTask);
            }
            HideComments();
            HideFinnishButton();
            HideCost();
            HideReturnForReworkButton();
            HideStartButton();

        }
    
            
        

        /// <summary>
        /// <Author> Gabriel Vesel </Author>
        /// </summary>
        private void btnReturnForRework_Click(object sender, RoutedEventArgs e)
        {
            TaskStatus inProgressStatus;

            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                inProgressStatus = taskStatusService.GetInProgressStatus();
            }

            SelectedTask.TaskStatusId = inProgressStatus.Id;
            txtTaskStatus.Text = inProgressStatus.Name;

            ShowFinishButton();
            using (var taskRepository = new TaskRepository())
            {
                var taskService = new TaskService(taskRepository);
                taskService.Update(SelectedTask);
            }
            HideReturnForReworkButton();
        }

        private void btnStartTask_Click(object sender, RoutedEventArgs e)
        {
            ShowComments();

            HideStartButton();
            ShowFinishButton();

            TaskStatus inProgressStatus;

            using( var taskStatusRepository = new TaskStatusRepository() ) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                inProgressStatus = taskStatusService.GetInProgressStatus();
            }

            SelectedTask.TaskStatusId = inProgressStatus.Id;
            SelectedTask.StartTime = DateTime.Now;
            txtTaskStatus.Text = inProgressStatus.Name;
            using (var taskRepository = new TaskRepository())
            {
                var taskService = new TaskService(taskRepository);
                taskService.Update(SelectedTask);
            }
        }

        /// <summary>
        /// <Author> Gabriel Vesel </Author>
        /// </summary>
        private void decCost_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            DecimalUpDown decimalUpDown = sender as DecimalUpDown;
            if (!char.IsDigit(e.Text, e.Text.Length - 1) && e.Text != ",")
            {
                e.Handled = true;
            }
            else if (e.Text == ",")
            {
                if (decimalUpDown.Text.Contains(","))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Project project;

                using (var projectRepository = new ProjectRepository()) 
                {
                    ProjectService projectService = new ProjectService(projectRepository);
                    project = projectService.GetProjectById(SelectedTask.ProjectId);
                }

                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;

                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(project);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
    }
}
