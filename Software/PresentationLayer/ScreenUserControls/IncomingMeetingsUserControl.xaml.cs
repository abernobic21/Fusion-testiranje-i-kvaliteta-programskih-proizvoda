using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using System.Collections.Generic;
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
            using (var meetingRepository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(meetingRepository);
                dgIncomingMeetings.ItemsSource = meetingService.GetAllIncomingMeetingsByUserId(Authenticator.LoggedInUser.Id);
            }
            ChangeScheaduledMeetingsHeader();
        }
        private void ChangeScheaduledMeetingsHeader()
        {
            HideHeaders();
            ChangeTaskHeadersIndexes();
            ChangeTaskDateFormats();
            RenameTaskHeaders();
        }

        private void HideHeaders()
        {
            var headersToHide = new List<string> { "Id", "ProjectId", "Description", "Record", "Attendees", "FinishTime" };
            dgIncomingMeetings.HideHeaders(headersToHide);
        }

        private void ChangeTaskHeadersIndexes()
        {
            var headerIndexes = new Dictionary<string, int>
            {
                { "Subject", 0 },
                { "Project", 1 },
                { "HoldingTime", 2 }
            };
            dgIncomingMeetings.ChangeHeaderIndexes(headerIndexes);
        }

        private void ChangeTaskDateFormats()
        {
            dgIncomingMeetings.SetStandardDateFormat("HoldingTime");
        }

        private void RenameTaskHeaders()
        {
            var headerNames = new Dictionary<string, string>
            {
                { "Subject", "Predmet" },
                { "Project", "Projekt" },
                { "HoldingTime", "Vrijeme početka" }
            };
            dgIncomingMeetings.RenameHeaders(headerNames);
        }
    }
}
