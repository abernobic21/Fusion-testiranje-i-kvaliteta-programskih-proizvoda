using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Forms;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using SaveFileDialog = System.Windows.Forms.SaveFileDialog;
using BusinessLogicLayer.PDF_generation;
using System.Linq;
using PresentationLayer.UserControls;
using BusinessLogicLayer.Exceptions;
using System.Threading.Tasks;
using Task = EntitiesLayer.Task;
using TaskStatus = EntitiesLayer.TaskStatus;
using BusinessLogicLayer.Authorization;

namespace PresentationLayer.ScreenUserControls {

    public partial class ProjectDetailsUserControl : System.Windows.Controls.UserControl
    {
        private Project SelectedProject;
        public ProjectDetailsUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;
            ProjectAuthorizer.SetProjectRole(selectedProject.Id);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            lblProjectName.Content = "Projekt: " + SelectedProject.Name;

            btnDeleteProject.Content = new DeleteButton();
            btnEditProject.Content = new EditButton();
            btnLeaveProject.Content = new LeaveButton();
            btnClearFilter.Content = new CancelButton();

            LoadAllTeamMembers();
            LoadTaskData();
            SetButtonsByUsersProjectRole();
        }

        private void SetButtonsByUsersProjectRole() {
            if (ProjectAuthorizer.IsProjectLeader()) {
                btnLeaveProject.Visibility = Visibility.Collapsed;

            }
            else {
                btnDeleteProject.Visibility = Visibility.Collapsed;
                btnEditProject.Visibility = Visibility.Collapsed;
                btnDeleteMember.Visibility = Visibility.Collapsed;
                btnAddMember.Visibility = Visibility.Collapsed;
                btnDeleteTask.Visibility = Visibility.Collapsed;
                btnAddTask.Visibility = Visibility.Collapsed;
                btnFinishProject.Visibility = Visibility.Collapsed;
            }
        }

        
        private void LoadTaskData()
        {
            var taskStatusService = new TaskStatusService();
            cboTaskStatus.ItemsSource = taskStatusService.GetAll();

            var taskService = new TaskService();
            dgTasks.ItemsSource = taskService.GetTasksByProjectId(SelectedProject.Id);
            ChangeTaskDataGridColumnHeaders();
        }

        private void ChangeTaskDataGridColumnHeaders() { 
        
            dgTasks.Columns.SingleOrDefault(c=>c.Header.ToString()=="Id").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskStatusId").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskPriorityId").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Assignees").Visibility = Visibility.Hidden;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Visibility = Visibility.Hidden;

            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").DisplayIndex = 0;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").DisplayIndex = 1;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "StartTime").DisplayIndex =2;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").DisplayIndex = 3;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").DisplayIndex = 4;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskPriority").DisplayIndex = 5;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskStatus").DisplayIndex = 6;
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Expenses").DisplayIndex = 7;

            var startDateFinishedProjectsColumn = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "StartTime") as DataGridTextColumn;
            var binding = startDateFinishedProjectsColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy HH:mm";

            var deadlineColumn = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline") as DataGridTextColumn;
            binding = deadlineColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy HH:mm";

            var finishTimeColumn = dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime") as DataGridTextColumn;
            binding = finishTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy HH:mm";

            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Header = "Opis";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Deadline").Header = "Rok";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "Expenses").Header = "Troškovi";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "StartTime").Header = "Vrijeme početka";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").Header = "Vrijeme Završetka";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskPriority").Header = "Prioritet";
            dgTasks.Columns.SingleOrDefault(c => c.Header.ToString() == "TaskStatus").Header = "Status";

        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void LoadAllTeamMembers()
        {
            var teamMemberService = new TeamMemberService();
            dgTeamMembers.ItemsSource = teamMemberService.GetProjectTeamMembers(SelectedProject.Id);
            ChangeTeamMembersDataGridColumnHeaders();
            
        }

        private void ChangeTeamMembersDataGridColumnHeaders()
        {
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "UserId").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "InviteAccepted").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectRoleId").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "Assignees").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "Attendees").Visibility = Visibility.Hidden;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Visibility = Visibility.Hidden;

            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "User").DisplayIndex = 0;
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectRole").DisplayIndex = 1;

            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "User").Header = "Korisničko ime";
            dgTeamMembers.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectRole").Header = "Uloga";

        }


        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnAddMember_Click(object sender, RoutedEventArgs e)
        {
            AddMemberUserControl addMemberUserControl = new AddMemberUserControl(SelectedProject);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            mainUserControl.contentControl.Content = addMemberUserControl;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnDeleteMember_Click(object sender, RoutedEventArgs e)
        {
            TeamMember selectedMember = dgTeamMembers.SelectedItem as TeamMember;
            ProjectRoleService projectRole = new ProjectRoleService();
            var projectLeaderRole = projectRole.GetProjectLeaderRole(); 
            if(selectedMember != null && selectedMember.ProjectRole.Id != projectLeaderRole.Id)
            {
                lblMemberDeletionWarning.Visibility = Visibility.Collapsed;
                var teamMemberService = new TeamMemberService();
                teamMemberService.RemoveTeamMember(selectedMember);
                LoadAllTeamMembers();
            }
            else
            {
                lblMemberDeletionWarning.Visibility = Visibility.Visible;
            }
        }

        private void btnOpenTask_Click(object sender, RoutedEventArgs e)
        {
            Task selectedTask = dgTasks.SelectedItem as Task;

            bool isLeader = ProjectAuthorizer.IsProjectLeader();
            if(isLeader && selectedTask != null)
            {
                try
                {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new TaskDetailProjectLeaderUserControl(selectedTask);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
            else if(!isLeader && selectedTask != null)
            {
                try
                {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new TaskDetailsUserControl(selectedTask);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
            
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        private void btnGeneratePdfReport_Click(object sender, RoutedEventArgs e)
        {
            string selectedPath = GetSavePath();
            if(selectedPath != null) {
                PdfGenerator pdfGenerator = new PdfGenerator(new ProjectReportPdfContentGenerator(SelectedProject));
                try
                {

                    System.Threading.Tasks.Task.Run(() =>
                    {
                        pdfGenerator.GeneratePdf(selectedPath);
                    }); 
                }
                catch(PdfGenerationException ex)
                {
                    System.Windows.MessageBox.Show(ex.Info, "Greška kod generiranja PDF izvještaja", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        private string GetSavePath()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF datoteke (*.pdf)|*.pdf";
            saveFileDialog.Title = "Odaberi mjesto za spremanje PDF-a";
            saveFileDialog.DefaultExt = "pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                return saveFileDialog.FileName;
            }
            else
            {
                return null; 
            }
        }

        private void btnProjectStatistics_Click(object sender, RoutedEventArgs e) {
            try {
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new ProjectStatisticsUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

        private void btnMeetings_Click(object sender, RoutedEventArgs e) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedProject);
            } catch (Exception ex) {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }


        private void btnFinishProject_Click(object sender, RoutedEventArgs e) {
            MessageBoxResult result = System.Windows.MessageBox.Show("Jeste li sigurni da želite završiti projekt?", "Završavanje projekta", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes) {
                var projectService = new ProjectService();
                projectService.FinishProject(SelectedProject.Id);
                try {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new ProjectManagementUserControl();
                } catch (Exception ex) {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {
            AddTaskUserControl addTaskUserControl = new AddTaskUserControl(SelectedProject);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            MainUserControl mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            mainUserControl.contentControl.Content = addTaskUserControl;

        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void btnDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            Task task = dgTasks.SelectedItem as Task;
            if(task != null)
            {
                var taskService = new TaskService();
                taskService.RemoveTask(task);
                LoadTaskData();
            }
        }

        private void btnEditProject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new UpdateProjectUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }
        /// <summary>
        /// <Author>Karlo Miloš</Author>
        /// </summary>
        private void btnDeleteProject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBoxResult result = System.Windows.MessageBox.Show("Jeste li sigurni da želite izbrisati projekt?", "Brisanje projekta", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                var projectService = new ProjectService();
                projectService.DeleteProject(SelectedProject);
                try
                {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new ProjectManagementUserControl();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }


        /// <summary>
        /// <Author>Karlo Miloš</Author>
        /// </summary>
        private void btnLeaveProject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBoxResult result = System.Windows.MessageBox.Show("Jeste li sigurni da želite napustiti projekt?", "Napuštanje projekta", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                var teamMemberService = new TeamMemberService();
                var teamMember = new TeamMember
                {
                    UserId = Authenticator.LoggedInUser.Id,
                    ProjectId = SelectedProject.Id
                };
                teamMemberService.RemoveTeamMember(teamMember);
                try
                {
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new ProjectManagementUserControl();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
            }
        }

		private void btnClearFilter_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{

			chbShowMyTasks.IsChecked = false;
			LoadTaskData();
			btnClearFilter.Visibility = Visibility.Hidden;
		}

		private void FilterTasks()
        {
			var taskService = new TaskService();
			TaskStatus taskStatus = cboTaskStatus.SelectedItem as TaskStatus;
            bool showUserTasks = chbShowMyTasks.IsChecked==true;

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

			btnClearFilter.Visibility = taskStatus != null || showUserTasks ? Visibility.Visible : Visibility.Hidden;

		}

		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		private void btnFilterTasks_Click(object sender, RoutedEventArgs e)
		{
            FilterTasks();
		}


		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		private void chbShowMyTasks_Checked(object sender, RoutedEventArgs e)
        {
            FilterTasks();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        private void chbShowMyTasks_Unchecked(object sender, RoutedEventArgs e)
        {
            FilterTasks();
		}

    }
}
