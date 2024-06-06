using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for MeetingDetailsUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class MeetingDetailsUserControl : UserControl
    {
        private Meeting SelectedMeeting;
        public MeetingDetailsUserControl(Meeting selectedMeeting)
        {
            InitializeComponent();
            SelectedMeeting = selectedMeeting;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            SetButtonsByUsersProjectRole();
            btnBack.Content = new BackButton();
            lblMeetingName.Content += SelectedMeeting.Subject;
            lblMeetingHoldingTime.Content += SelectedMeeting.HoldingTime.ToString();
            txtMeetingDescription.Text = SelectedMeeting.Description;

            using (var attendeeRepository = new AttendeeRepository())
            {
                AttendeeService attendeeService = new AttendeeService(attendeeRepository);
                ltvAttendees.ItemsSource = attendeeService.GetAllMeetingAttendees(SelectedMeeting.Id);
            }

            txtMeetingRecord.Text = SelectedMeeting.Record;
        }

        private void btnFinishMeeting_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Meeting meeting = PrepareMeetingForUpdate(true);
                meeting.FinishTime = DateTime.Now;
                UpdateMeeting(meeting);
                ChangeContent();
            }
            catch (BusinessLogicLayer.Exceptions.ValidationException ex)
            {
                MessageBox.Show(ex.Info);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void SetButtonsByUsersProjectRole()
        {
            if (ProjectAuthorizer.UsersProjectRole.Name == "Član")
            {
                btnFinishMeeting.Visibility = Visibility.Collapsed;
                btnSave.Visibility = Visibility.Collapsed;

            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Meeting meeting = PrepareMeetingForUpdate(false);
                meeting.FinishTime = null;
                UpdateMeeting(meeting);
                ChangeContent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private Meeting PrepareMeetingForUpdate(bool tryToFinishMeeting)
        {
            if ((string.IsNullOrWhiteSpace(txtMeetingRecord.Text) || ltvAttendees.SelectedItems.Count == 0) && tryToFinishMeeting)
            {
                throw new BusinessLogicLayer.Exceptions.ValidationException("Kako bi završili sastanak, morate evidentirati članove i napisati zapisnik.");
            }

            Meeting meeting = new Meeting
            {
                Id = SelectedMeeting.Id,
                Record = txtMeetingRecord.Text,
                Description = txtMeetingDescription.Text,
            };
            foreach (Attendee selectedAttendee in ltvAttendees.SelectedItems)
            {
                Attendee attendee = new Attendee
                {
                    TeamMemberUserId = selectedAttendee.TeamMemberUserId,
                    Attended = true,
                    MeetingId = selectedAttendee.MeetingId,
                };
                meeting.Attendees.Add(attendee);
            }
            return meeting;
        }

        private void UpdateMeeting(Meeting meeting)
        {
            using (var meetingRepository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(meetingRepository);
                meetingService.UpdateMeeting(meeting);
            }
        }

        private void ChangeContent()
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
            if (mainUserControl != null)
            {
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedMeeting.Project);
            }
        }

        private void btnBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedMeeting.Project);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


    }
}
