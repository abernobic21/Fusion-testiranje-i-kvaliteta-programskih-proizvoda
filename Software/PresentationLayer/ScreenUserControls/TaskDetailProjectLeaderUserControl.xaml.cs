using BusinessLogicLayer.Services;
using BusinessLogicLayer;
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
using PresentationLayer.UserControls;
using Xceed.Wpf.Toolkit;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for TaskDetailProjectLeaderUserControl.xaml
    /// <Author> Nino Lončar, Gabriel Vesel prilagodio za project leader-a </Author>
    /// </summary>
    public partial class TaskDetailProjectLeaderUserControl : UserControl
    {
        private EntitiesLayer.Task SelectedTask;
        public TaskDetailProjectLeaderUserControl(EntitiesLayer.Task selectedTask)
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

        private bool CheckAuthorization()
        {
            var taskAuthorizer = new TaskAuthorizer();
            bool userIsAssignee = taskAuthorizer.CheckIfUserIsAssignee(SelectedTask.Id);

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
                    }
                    break;
                case "u tijeku":
                    ShowFinishButton();
                    break;
                case "čeka pregled":
                    ShowReturnForReworkButton();
                    break;
                case "završen":

                    HideCost();
                    HideFinnishButton();
                    break;
            }
        }
        /*
        if (status == "nije započet" && isAssignee)
        {
            txtComment.Visibility = Visibility.Hidden;
            btnAddComment.Visibility = Visibility.Hidden;
            lblComment.Visibility = Visibility.Hidden;
            btnStartTask.Visibility = Visibility.Visible;
        }
         else if(status == "nije započet" && !isAssignee)
        {
            txtComment.Visibility = Visibility.Hidden;
            btnAddComment.Visibility = Visibility.Hidden;
            lblComment.Visibility = Visibility.Hidden;
            btnFinishTask.Margin = new Thickness(20, 0, 50, 0);
        }
        if (status == "u tijeku" && isAssignee) 
        {
            btnFinishTask.Margin = new Thickness(20, 0, 50, 0);

        }
        else if (status == "u tijeku" && !isAssignee) {
            btnFinishTask.Margin = new Thickness(20, 0, 50, 0);

        } 

        else if (status == "čeka pregled")
        {
            btnReturnForRework.Visibility = Visibility.Visible;
            btnReturnForRework.Margin = new Thickness(20, 0, 50, 0);
        }
        else if (status == "završen")
        {
            txtComment.Visibility = Visibility.Hidden;
            btnAddComment.Visibility = Visibility.Hidden;
            lblComment.Visibility = Visibility.Hidden;
            lblCost.Visibility = Visibility.Collapsed;
            decCost.Visibility = Visibility.Collapsed;
            btnFinishTask.Visibility = Visibility.Collapsed;
        }
        */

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
                var progressCommentService = new ProgressCommentService();
                progressCommentService.AddProgressComment(progressComment);
                LoadComments();
            }
        }


        /// <summary>
        /// <Author> Gabriel Vesel </Author>
        /// </summary>
        private void btnFinishTask_Click(object sender, RoutedEventArgs e) {
            var taskStatusService = new TaskStatusService();
            decimal cost = (decimal)decCost.Value;
            EntitiesLayer.TaskStatus finishedStatus = taskStatusService.GetFinishedStatus();

            var taskService = new TaskService();

            SelectedTask.TaskStatusId = finishedStatus.Id;
            SelectedTask.Expenses = cost;
            SelectedTask.FinishTime = DateTime.Now;

            if (SelectedTask.StartTime == null) {
                SelectedTask.StartTime = DateTime.Now;
            }

            txtTaskStatus.Text = finishedStatus.Name;

            taskService.Update(SelectedTask);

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
            var taskStatusService = new TaskStatusService();
            EntitiesLayer.TaskStatus inProgressStatus = taskStatusService.GetInProgressStatus();

            var taskService = new TaskService();

            SelectedTask.TaskStatusId = inProgressStatus.Id;
            txtTaskStatus.Text = inProgressStatus.Name;

            ShowFinishButton();
            taskService.Update(SelectedTask);

            HideReturnForReworkButton();
        }

        private void btnStartTask_Click(object sender, RoutedEventArgs e)
        {
            ShowComments();

            HideStartButton();
            ShowFinishButton();

            var taskStatusService = new TaskStatusService();
            EntitiesLayer.TaskStatus inProgressStatus = taskStatusService.GetInProgressStatus();

            var taskService = new TaskService();

            SelectedTask.TaskStatusId = inProgressStatus.Id;
            SelectedTask.StartTime = DateTime.Now;
            txtTaskStatus.Text = inProgressStatus.Name;

            taskService.Update(SelectedTask);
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
                ProjectService projectService = new ProjectService();
                Project project = projectService.GetProjectById(SelectedTask.ProjectId);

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
