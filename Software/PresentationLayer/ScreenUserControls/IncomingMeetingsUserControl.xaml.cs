using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for IncomingMeetingsUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class IncomingMeetingsUserControl : UserControl
    {
        public IncomingMeetingsUserControl()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            MeetingService meetingService = new MeetingService();
            dgIncomingMeetings.ItemsSource = meetingService.GetAllIncomingMeetingsByUserId(Authenticator.LoggedInUser.Id);
            ChangeScheaduledMeetingsHeader();
        }
        private void ChangeScheaduledMeetingsHeader()
        {
            HideColumns(dgIncomingMeetings, new string[] { "Id", "ProjectId", "Description", "Record", "Attendees", "FinishTime" });

            SetColumnDisplayIndex(dgIncomingMeetings, new (string header, int index)[] {
                ("Subject", 0),
                ("Project", 1),
                ("HoldingTime", 2)
            });

            var holdingTimeColumn = dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime") as DataGridTextColumn;
            var binding = holdingTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy hh:MM";

            SetColumnHeaders(dgIncomingMeetings, new (string header, string displayName)[] {
                ("Subject", "Predmet"),
                ("Project", "Projekt"),
                ("HoldingTime", "Vrijeme početka")
            });
        }

        private void HideColumns(DataGrid dataGrid, string[] columnHeaders)
        {
            foreach (var header in columnHeaders)
            {
                var column = dataGrid.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null)
                {
                    column.Visibility = Visibility.Hidden;
                }
            }
        }

        private void SetColumnDisplayIndex(DataGrid dataGrid, (string header, int index)[] columnIndex)
        {
            foreach (var (header, index) in columnIndex)
            {
                var column = dataGrid.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null)
                {
                    column.DisplayIndex = index;
                }
            }
        }

        private void SetColumnHeaders(DataGrid dataGrid, (string header, string displayName)[] columnHeaders)
        {
            foreach (var (header, displayName) in columnHeaders)
            {
                var column = dataGrid.Columns.SingleOrDefault(c => c.Header.ToString() == header);
                if (column != null)
                {
                    column.Header = displayName;
                }
            }
        }
    }
}
