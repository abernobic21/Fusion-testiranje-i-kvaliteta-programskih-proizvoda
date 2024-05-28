using BusinessLogicLayer;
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
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public partial class TaskDetailsUserControl : UserControl
    {
        private Task SelectedTask;
        public TaskDetailsUserControl(Task selectedTask)
        {
            InitializeComponent();
            SelectedTask = selectedTask;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            lblTaskName.Content = SelectedTask.Name;
            txtDeadline.Text = SelectedTask.Deadline.ToString();
            txtTaskPriority.Text = SelectedTask.TaskPriority.Name;
            txtTaskStatus.Text = SelectedTask.TaskStatus.Name;
            txtTaskDescription.Text = SelectedTask.Description;

            btnBack.Content = new BackButton();

            LoadComments();
            LoadAssignees();

            DisplayControls();

        }

        private void DisplayControls()
        {
            var taskAuthorizer = new TaskAuthorizer();
            bool userIsAssignee = taskAuthorizer.CheckIfUserIsAssignee(SelectedTask.Id);

            if (userIsAssignee == false)
            {
                txtComment.Visibility = Visibility.Hidden;
                btnAddComment.Visibility = Visibility.Hidden;
                lblComment.Visibility = Visibility.Hidden;
            }
            else
            {
                CheckTaskStatus();
            }
        }

        private void LoadAssignees()
        {
            var assigneeService = new AssigneeService();
            dgAssignees.ItemsSource = assigneeService.GetAssigneesAsViewsByTaskId(SelectedTask.Id);

            dgAssignees.Columns.FirstOrDefault(c => c.Header.ToString() == "Username").Header = "Korisničko ime";
            dgAssignees.Columns.FirstOrDefault(c => c.Header.ToString() == "ProjectRole").Header = "Uloga";
        }

        private void LoadComments()
        {
            var progressCommentService = new ProgressCommentService();
            dgComments.ItemsSource = progressCommentService.GetAllCommentsByTaskId(SelectedTask.Id);

            dgComments.Columns.FirstOrDefault(c => c.Header.ToString() == "Username").DisplayIndex = 0;
            dgComments.Columns.FirstOrDefault(c => c.Header.ToString() == "Date").DisplayIndex = 1;
            dgComments.Columns.FirstOrDefault(c => c.Header.ToString() == "Comment").DisplayIndex = 2;


            dgComments.Columns.FirstOrDefault(c => c.Header.ToString() == "Username").Header = "Korisničko ime";
            dgComments.Columns.FirstOrDefault(c => c.Header.ToString() == "Date").Header = "Datum";
            dgComments.Columns.FirstOrDefault(c => c.Header.ToString() == "Comment").Header = "Komentar";


        }

        private void CheckTaskStatus()
        {
            string status = SelectedTask.TaskStatus.Name.ToLower();

            if(status =="nije započet")
            {
                txtComment.Visibility = Visibility.Hidden;
                btnAddComment.Visibility = Visibility.Hidden;
                lblComment.Visibility = Visibility.Hidden;
                btnStartTask.Visibility = Visibility.Visible;
                btnStartTask.Margin = new Thickness(20, 0, 50, 0);

            } 
            else if (status =="u tijeku")
            {
                btnGiveForReview.Visibility = Visibility.Visible;
                btnGiveForReview.Margin = new Thickness(20, 0, 50, 0);
            }
            else if(status == "završen")
            {
                txtComment.Visibility = Visibility.Hidden;
                btnAddComment.Visibility = Visibility.Hidden;
                lblComment.Visibility = Visibility.Hidden;
            }

        }

        private void btnAddComment_Click(object sender, RoutedEventArgs e)
        {

            if(txtComment.Text.Length > 0)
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
                var progressCommentService = new ProgressCommentService();
                progressCommentService.AddProgressComment(progressComment);
                LoadComments();
				lblMessage.Visibility = Visibility.Hidden;
			}
            else
            {
                lblMessage.Foreground = Brushes.DarkRed;
				lblMessage.Visibility = Visibility.Visible;
            }
        }
        private void btnStartTask_Click(object sender, RoutedEventArgs e)
        {
            btnGiveForReview.Visibility = Visibility.Visible;
            txtComment.Visibility = Visibility.Visible;
            btnAddComment.Visibility = Visibility.Visible;
            lblComment.Visibility = Visibility.Visible;
            btnStartTask.Visibility = Visibility.Collapsed;
            btnGiveForReview.Margin = new Thickness(20, 0, 50, 0);

            var taskStatusService = new TaskStatusService();
            TaskStatus inProgressStatus = taskStatusService.GetInProgressStatus();

            var taskService = new TaskService();

            SelectedTask.TaskStatusId = inProgressStatus.Id;
            SelectedTask.StartTime = DateTime.Now;
            txtTaskStatus.Text = inProgressStatus.Name;

            taskService.Update(SelectedTask);
            


        }

        private void btnGiveForReview_Click(object sender, RoutedEventArgs e)
        {
            btnGiveForReview.Visibility = Visibility.Collapsed;

            var taskStatusService = new TaskStatusService();
            TaskStatus waitingForReviewStatus = taskStatusService.GetWaitingForReviewStatus();

            var taskService = new TaskService();

            SelectedTask.TaskStatusId = waitingForReviewStatus.Id;
            txtTaskStatus.Text = waitingForReviewStatus.Name;

            taskService.Update(SelectedTask);

        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                ProjectService projectService = new ProjectService();
                Project project = projectService.GetProjectById(SelectedTask.ProjectId);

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
