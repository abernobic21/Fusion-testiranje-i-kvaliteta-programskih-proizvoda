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
using BusinessLogicLayer.Services;
using EntitiesLayer;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Definitions.Charts;
using LiveCharts.Wpf;
using PresentationLayer.UserControls;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for ProjectStatisticsUserControl.xaml
    /// <Author>Karlo Miloš</Author>
    /// </summary>
    public partial class ProjectStatisticsUserControl : UserControl {
        private Project SelectedProject;
        public SeriesCollection seriesCollection { get; set; }

        public ProjectStatisticsUserControl(Project project) {
            SelectedProject = project;
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            chtPieChart.DataTooltip.Visibility = Visibility.Hidden;
            btnBack.Content = new BackButton();
            
        }
        private void btnReturn_Click(object sender, RoutedEventArgs e) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                if (!SelectedProject.Finished)
                mainUserControl.contentControl.Content = new ProjectDetailsUserControl(SelectedProject);
                else 
                    mainUserControl.contentControl.Content = new FinishedProjectDetailsUserControl(SelectedProject);


            }
            catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        private void chtLineChart_Loaded(object sender, RoutedEventArgs e) {
            FillLineGraph();
            chtLineChart.Visibility = Visibility.Visible;
        }
        private void chtPieChart_Loaded(object sender, RoutedEventArgs e) {
            FillPieChart();
            chtPieChart.Visibility = Visibility.Visible;
        }

        private void FillPieChart() {
            TaskStatusService taskStatusService = new TaskStatusService();
            EntitiesLayer.TaskStatus notStartedTasksStatus = taskStatusService.GetNotStartedStatus();
            EntitiesLayer.TaskStatus inProgressTasksStatus = taskStatusService.GetInProgressStatus();
            EntitiesLayer.TaskStatus waitingForReviewTasksStatus = taskStatusService.GetWaitingForReviewStatus();
            EntitiesLayer.TaskStatus finishedTasksStatus = taskStatusService.GetFinishedStatus();

            TaskService taskService = new TaskService();
            int notStartedTasksCount = taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, notStartedTasksStatus.Id);
            int inProgressTasksCount = taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, inProgressTasksStatus.Id);
            int waitingForReviewTasksCount = taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, waitingForReviewTasksStatus.Id);
            int finishedTasksCount = taskService.GetTasksCountByProjectIdAndStatus(SelectedProject.Id, finishedTasksStatus.Id);

            bool noProjectTasks = true;

            seriesCollection = new SeriesCollection();
            if (notStartedTasksCount > 0) {
                noProjectTasks = false;
                var pieSeries = new PieSeries { Title = notStartedTasksStatus.Name, Values = new ChartValues<int> { notStartedTasksCount }, LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title} ({chartPoint.Y})", DataLabels = true };
                seriesCollection.Add(pieSeries);
            }
            if (inProgressTasksCount > 0) {
                noProjectTasks = false;
                var pieSeries = new PieSeries { Title = inProgressTasksStatus.Name, Values = new ChartValues<int> { inProgressTasksCount }, LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title} ({chartPoint.Y})", DataLabels = true };
                seriesCollection.Add(pieSeries);
            }
            if (waitingForReviewTasksCount > 0) {
                noProjectTasks = false;
                var pieSeries = new PieSeries { Title = waitingForReviewTasksStatus.Name, Values = new ChartValues<int> { waitingForReviewTasksCount }, LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title} ({chartPoint.Y})", DataLabels = true };
                seriesCollection.Add(pieSeries);
            }
            if (finishedTasksCount > 0) {
                noProjectTasks = false;
                var pieSeries = new PieSeries { Title = finishedTasksStatus.Name, Values = new ChartValues<int> { finishedTasksCount }, LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title} ({chartPoint.Y})", DataLabels = true };
                seriesCollection.Add(pieSeries);
            }
            if (noProjectTasks) {
                noProjectTasks = false;
                var pieSeries = new PieSeries { Title = "Ovaj projekt nema zadatke", Values = new ChartValues<int> { 1 }, LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title} ({chartPoint.Y})", DataLabels = true };
                seriesCollection.Add(pieSeries);
            }
            DataContext = this;
        }

        private void FillLineGraph() {
            chtLineChart.AxisX.Add(new Axis {
                LabelFormatter = val => new System.DateTime((long)val).ToString("dd-MM-yyyy")
            });

            TaskService taskService = new TaskService();
            var tasksWithExpenses = taskService.GetTasksWithExpensesByProjectId(SelectedProject.Id);
            double projectBudget = Convert.ToDouble(SelectedProject.Budget);
            
            var budgetSeries = new LineSeries();
            budgetSeries.Title = "Budžet projekta";
            budgetSeries.Values = new ChartValues<DateTimePoint>();
            budgetSeries.Stroke = new SolidColorBrush(Colors.Green);
            budgetSeries.Fill = System.Windows.Media.Brushes.Transparent;
            budgetSeries.LineSmoothness = 0;
            budgetSeries.Values.Add(new DateTimePoint(SelectedProject.StartDate ?? DateTime.Now, projectBudget));

            var expansesSeries = new LineSeries();
            expansesSeries.Title = "Trošak projekta:";
            expansesSeries.Values = new ChartValues<DateTimePoint>();
            expansesSeries.Stroke = new SolidColorBrush(Colors.Red);
            expansesSeries.Fill = System.Windows.Media.Brushes.Transparent; ;
            expansesSeries.LineSmoothness = 0;
            expansesSeries.Values.Add(new DateTimePoint(SelectedProject.StartDate ?? DateTime.Now, 0));

            if (SelectedProject.FinishDate != null) {
                if (SelectedProject.FinishDate.Value.Date == (SelectedProject.StartDate ?? DateTime.Now).Date) {
                    SelectedProject.FinishDate = SelectedProject.FinishDate.Value.AddDays(1);
                }
            }

            budgetSeries.Values.Add(new DateTimePoint(SelectedProject.StartDate ?? DateTime.Now, projectBudget));
            
            if (SelectedProject.FinishDate != null) {
               budgetSeries.Values.Add(new DateTimePoint(SelectedProject.FinishDate ?? DateTime.Now, projectBudget));
            } else {
                budgetSeries.Values.Add(new DateTimePoint(SelectedProject.FinishDate ?? DateTime.Now, projectBudget));
            }
            chtLineChart.Series.Add(budgetSeries);
            
            if (tasksWithExpenses.Count < 1) {
                if (SelectedProject.FinishDate != null) {
                  expansesSeries.Values.Add(new DateTimePoint(SelectedProject.FinishDate ?? DateTime.Now, 0));
                } else {
                    expansesSeries.Values.Add(new DateTimePoint(SelectedProject.FinishDate ?? DateTime.Now, 0));
                }
                chtLineChart.Series.Add(expansesSeries);
                DataContext = this;
                return;
            }
            
            double expansesSum = 0;
            
            for (int i = 0; i < tasksWithExpenses.Count; i++) {
                var finishTime = tasksWithExpenses[i].FinishTime ?? DateTime.Now;
                var expanses = Convert.ToDouble(tasksWithExpenses[i].Expenses);
                expansesSum += expanses;
                var point = new DateTimePoint(finishTime, expansesSum);
                expansesSeries.Values.Add(point);
            }
            
            if (SelectedProject.FinishDate != null) {
                var point = new DateTimePoint(SelectedProject.FinishDate ?? DateTime.Now, expansesSum);
                expansesSeries.Values.Add(point);
            }
            chtLineChart.Series.Add(expansesSeries);
            DataContext = this;
        }

       
    }
}
