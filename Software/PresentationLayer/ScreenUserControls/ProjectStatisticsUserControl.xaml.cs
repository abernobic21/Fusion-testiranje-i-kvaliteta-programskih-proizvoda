using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for ProjectStatisticsUserControl.xaml
    /// <Author>Karlo Miloš</Author>
    /// </summary>
    public partial class ProjectStatisticsUserControl : UserControl
    {
        private Project SelectedProject;
        public SeriesCollection seriesCollection { get; set; }

        public ProjectStatisticsUserControl(Project project)
        {
            SelectedProject = project;
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            chtPieChart.DataTooltip.Visibility = Visibility.Hidden;
            btnBack.Content = new BackButton();

        }
        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                if (!SelectedProject.Finished)
                    mainUserControl.contentControl.Content = new ProjectDetailsUserControl(SelectedProject);
                else
                    mainUserControl.contentControl.Content = new FinishedProjectDetailsUserControl(SelectedProject);


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void chtLineChart_Loaded(object sender, RoutedEventArgs e)
        {
            FillLineGraph();
            chtLineChart.Visibility = Visibility.Visible;
        }
        private void chtPieChart_Loaded(object sender, RoutedEventArgs e)
        {
            FillPieChart();
            chtPieChart.Visibility = Visibility.Visible;
        }

        private void FillPieChart()
        {
            using (var taskRepository = new TaskRepository())
            {
                TaskService taskService = new TaskService(taskRepository);

                var taskStatuses = GetTaskStatuses();
                var taskCounts = GetTaskCounts(taskService, taskStatuses);

                seriesCollection = new SeriesCollection();
                AddTaskSeries(taskCounts, taskStatuses);
            }
            DataContext = this;
        }

        private Dictionary<string, EntitiesLayer.TaskStatus> GetTaskStatuses()
        {
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                return new Dictionary<string, EntitiesLayer.TaskStatus>
                {
                    { "NotStarted", taskStatusService.GetNotStartedStatus() },
                    { "InProgress", taskStatusService.GetInProgressStatus() },
                    { "WaitingForReview", taskStatusService.GetWaitingForReviewStatus() },
                    { "Finished", taskStatusService.GetFinishedStatus() }
                };
            }
        }

        private Dictionary<string, int> GetTaskCounts(TaskService taskService, Dictionary<string, EntitiesLayer.TaskStatus> taskStatuses)
        {
            return new Dictionary<string, int>
            {
                { "NotStarted", taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, taskStatuses["NotStarted"].Id) },
                { "InProgress", taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, taskStatuses["InProgress"].Id) },
                { "WaitingForReview", taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, taskStatuses["WaitingForReview"].Id) },
                { "Finished", taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, taskStatuses["Finished"].Id) }
            };
        }

        private void AddTaskSeries(Dictionary<string, int> taskCounts, Dictionary<string, EntitiesLayer.TaskStatus> taskStatuses)
        {
            bool noProjectTasks = true;

            foreach (var taskCount in taskCounts)
            {
                if (taskCount.Value > 0)
                {
                    noProjectTasks = false;
                    var pieSeries = CreatePieSeries(taskStatuses[taskCount.Key].Name, taskCount.Value);
                    seriesCollection.Add(pieSeries);
                }
            }

            if (noProjectTasks)
            {
                var pieSeries = CreatePieSeries("Ovaj projekt nema zadatke", 1);
                seriesCollection.Add(pieSeries);
            }
        }

        private PieSeries CreatePieSeries(string title, int value)
        {
            return new PieSeries
            {
                Title = title,
                Values = new ChartValues<int> { value },
                LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title} ({chartPoint.Y})",
                DataLabels = true
            };
        }

        private void FillLineGraph()
        {
            ConfigureAxis();

            List<Task> tasksWithExpenses;

			using (var taskRepository = new TaskRepository())
            {
                var taskService = new TaskService(taskRepository);
                tasksWithExpenses = taskService.GetTasksWithExpensesByProjectId(SelectedProject.Id);
            }
            double projectBudget = Convert.ToDouble(SelectedProject.Budget);

            var budgetSeries = CreateLineSeries("Budžet projekta", Colors.Green);
            AddBudgetPoints(budgetSeries, projectBudget);

            var expensesSeries = CreateLineSeries("Trošak projekta:", Colors.Red);
            AddExpensePoints(expensesSeries, tasksWithExpenses);


            chtLineChart.Series.Add(budgetSeries);
            chtLineChart.Series.Add(expensesSeries);

            DataContext = this;
        }

        private void ConfigureAxis()
        {
            chtLineChart.AxisX.Add(new Axis
            {
                LabelFormatter = val => new System.DateTime((long)val).ToString("dd-MM-yyyy")
            });
        }

        private LineSeries CreateLineSeries(string title, Color color)
        {
            return new LineSeries
            {
                Title = title,
                Values = new ChartValues<DateTimePoint>(),
                Stroke = new SolidColorBrush(color),
                Fill = Brushes.Transparent,
                LineSmoothness = 0
            };
        }

        private void AddBudgetPoints(LineSeries series, double projectBudget)
        {
            var startDate = SelectedProject.StartDate ?? DateTime.Now;

            series.Values.Add(new DateTimePoint(startDate, projectBudget));

            if (SelectedProject.FinishDate != null)
            {
                series.Values.Add(new DateTimePoint(SelectedProject.FinishDate.Value, projectBudget));
            }
            else
            {
                series.Values.Add(new DateTimePoint(DateTime.Now, projectBudget));
            }
        }

        private void AddExpensePoints(LineSeries series, List<Task> tasksWithExpenses)
        {
            var startDate = SelectedProject.StartDate ?? DateTime.Now;

            series.Values.Add(new DateTimePoint(startDate, 0));

            if (tasksWithExpenses.Count < 1)
            {
                AddEndPoint(series, 0);
                return;
            }

            double expensesSum = 0;

            foreach (var task in tasksWithExpenses)
            {
                var finishTime = task.FinishTime ?? DateTime.Now;
                var expenses = Convert.ToDouble(task.Expenses);
                expensesSum += expenses;
                var point = new DateTimePoint(finishTime, expensesSum);
                series.Values.Add(point);
            }

            AddEndPoint(series, expensesSum);
        }

        private void AddEndPoint(LineSeries series, double expensesSum)
        {
            if (SelectedProject.FinishDate != null)
            {
                series.Values.Add(new DateTimePoint(SelectedProject.FinishDate.Value, expensesSum));
            }
            else
            {
                series.Values.Add(new DateTimePoint(DateTime.Now, expensesSum));
            }
        }
    }
}
