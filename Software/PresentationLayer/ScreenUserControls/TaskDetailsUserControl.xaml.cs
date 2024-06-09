using BusinessLogicLayer;
using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PresentationLayer.ScreenUserControls
{
	/// <summary>
	/// <Author>Nino Lončar</Author>
	/// </summary>
	public partial class TaskDetailsUserControl : UserControl
    {
        private readonly Task SelectedTask;

		public TaskDetailsUserControl(Task selectedTask)
        {
            InitializeComponent();
            SelectedTask = selectedTask;

		}

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
			btnBack.Content = new BackButton();

			ShowTaskData();
            LoadComments();
            LoadAssignees();
            DisplayControls();

        }

        private void ShowTaskData()
        {
			lblTaskName.Content = SelectedTask.Name;
			txtDeadline.Text = SelectedTask.Deadline.ToString();
			txtTaskPriority.Text = SelectedTask.TaskPriority.Name;
			txtTaskStatus.Text = SelectedTask.TaskStatus.Name;
			txtTaskDescription.Text = SelectedTask.Description;
		}

        private void DisplayControls()
        {
			bool userIsAssignee;

			using(var assigneeRepository = new AssigneeRepository())
			{
				var assigneeService = new AssigneeService(assigneeRepository);
				var taskAuthorizer = new TaskAuthorizer(assigneeService);
				userIsAssignee = taskAuthorizer.CheckIfUserIsAssignee(Authenticator.LoggedInUser.Id, SelectedTask.Id);
			}


            if (!userIsAssignee)
            {
                HideCommentingControls();

			}
            else
            {
                CheckTaskStatus();
            }
        }

        private void HideCommentingControls()
        {
			txtComment.Visibility = Visibility.Hidden;
			btnAddComment.Visibility = Visibility.Hidden;
			lblComment.Visibility = Visibility.Hidden;
		}

        private void LoadAssignees()
        {

			using (var assigneeRepository = new AssigneeRepository()) {
				var assigneeService = new AssigneeService(assigneeRepository);

				dgAssignees.ItemsSource = assigneeService.GetAssigneesAsViewsByTaskId(SelectedTask.Id);
			}
			var headerNames = new Dictionary<string, string>
			{
				{"Username","Korisničko ime" },
				{"ProjectRole","Uloga" },
			};

            dgAssignees.RenameHeaders(headerNames);


		}
		private void LoadComments()
        {
			using (var progressCommentRepository = new ProgressCommentRepository())
			{
				var progressCommentService = new ProgressCommentService(progressCommentRepository);
				dgComments.ItemsSource = progressCommentService.GetAllCommentsByTaskId(SelectedTask.Id);
			}

			dgComments.SetStandardDateTimeFormat("Date");

			var headerIndexes = new Dictionary<string, int>
			{
				{"Username",0 },
				{"Date",1 },
				{"Comment",2 }
			};
			dgComments.ChangeHeaderIndexes(headerIndexes);

			var headerNames = new Dictionary<string, string>
			{
				{"Username","Korisničko ime" },
				{"Date","Datum" },
				{"Comment","Komentar" }
			};

			dgComments.RenameHeaders(headerNames);


		}

		private void CheckTaskStatus()
        {
            string status = SelectedTask.TaskStatus.Name.ToLower();

            if(status =="nije započet")
            {
                HideCommentingControls();
                ShowButton(btnStartTask);

            } 
            else if (status =="u tijeku")
            {
                ShowButton(btnGiveForReview);
            }
            else if(status == "završen")
            {
                HideCommentingControls();

			}

        }
        private void ShowButton(Button button)
        {
            button.Visibility = Visibility.Visible;
            button.Margin = new Thickness(20, 0, 50, 0);
		}

        private void btnAddComment_Click(object sender, RoutedEventArgs e)
        {

            if(txtComment.Text.Length > 0)
            {
                AddComment();

				txtComment.Text = "";
				LoadComments();
				lblMessage.Visibility = Visibility.Hidden;
			}
            else
            {
                ShowErrorMessage();

			}
        }

		private void AddComment()
		{
			ProgressComment progressComment = new ProgressComment
			{
				AssigneeTaskId = SelectedTask.Id,
				AssigneeTeamMemberProjectId = SelectedTask.ProjectId,
				AssigneeTeamMemberUserId = Authenticator.LoggedInUser.Id,
				Date = DateTime.Now,
				Comment = txtComment.Text
			};
			using (var progressCommentRepository = new ProgressCommentRepository())
			{
				var progressCommentService = new ProgressCommentService(progressCommentRepository);
				progressCommentService.AddProgressComment(progressComment);
			}
		}


		private void ShowErrorMessage()
        {
			lblMessage.Foreground = Brushes.DarkRed;
			lblMessage.Visibility = Visibility.Visible;
		}

        private void btnStartTask_Click(object sender, RoutedEventArgs e)
        {
            UpdateUiForStartedTask();
            SetTaskStatusToInProgress();

		}
        private void UpdateUiForStartedTask()
        {
			btnStartTask.Visibility = Visibility.Collapsed;
            ShowCommentingControls();
			ShowButton(btnGiveForReview);
		}
        private void ShowCommentingControls()
        {
			txtComment.Visibility = Visibility.Visible;
			btnAddComment.Visibility = Visibility.Visible;
			lblComment.Visibility = Visibility.Visible;
		}
        private void SetTaskStatusToInProgress()
        {
			TaskStatus inProgressStatus;

            using ( var taskStatusRepository = new TaskStatusRepository() ) {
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
        private void btnGiveForReview_Click(object sender, RoutedEventArgs e)
        {
            btnGiveForReview.Visibility = Visibility.Collapsed;
			SetTaskStatusToWaitingForReview();
		}
		private void SetTaskStatusToWaitingForReview()
		{
			TaskStatus waitingForReviewStatus;

			using( var taskStatusRepository = new TaskStatusRepository() ) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                waitingForReviewStatus = taskStatusService.GetWaitingForReviewStatus();
            }

			SelectedTask.TaskStatusId = waitingForReviewStatus.Id;
			txtTaskStatus.Text = waitingForReviewStatus.Name;
			using (var taskRepository = new TaskRepository())
			{
				var taskService = new TaskService(taskRepository);
				taskService.Update(SelectedTask);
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
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
