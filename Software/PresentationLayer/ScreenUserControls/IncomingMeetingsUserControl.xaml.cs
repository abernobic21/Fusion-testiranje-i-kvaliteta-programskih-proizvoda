using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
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

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for IncomingMeetingsUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class IncomingMeetingsUserControl : UserControl {
        public IncomingMeetingsUserControl() {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            MeetingService meetingService = new MeetingService();
            dgIncomingMeetings.ItemsSource = meetingService.GetAllIncomingMeetingsByUserId(Authenticator.LoggedInUser.Id);
            ChangeScheaduledMeetingsHeader();
        }
        private void ChangeScheaduledMeetingsHeader() {
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Id").Visibility = Visibility.Hidden;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "ProjectId").Visibility = Visibility.Hidden;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Description").Visibility = Visibility.Hidden;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Record").Visibility = Visibility.Hidden;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Attendees").Visibility = Visibility.Hidden;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishTime").Visibility = Visibility.Hidden;


            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Subject").DisplayIndex = 0;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").DisplayIndex = 1;
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime").DisplayIndex = 2;

            var holdingTimeColumn = dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime") as DataGridTextColumn;
            var binding = holdingTimeColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy hh:MM";

            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Subject").Header = "Predmet";
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "Project").Header = "Projekt";
            dgIncomingMeetings.Columns.SingleOrDefault(c => c.Header.ToString() == "HoldingTime").Header = "Vrijeme početka";
        }
    }
}
