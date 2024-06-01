using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using PresentationLayer.UserControls;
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

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for MeetingDetailsUserControl.xaml
    /// <Author> Karlo Miloš </Author>
    /// </summary>
    public partial class MeetingDetailsUserControl : UserControl {
        private Meeting SelectedMeeting;
        public MeetingDetailsUserControl(Meeting selectedMeeting) {
            InitializeComponent();
            SelectedMeeting = selectedMeeting;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            AttendeeService attendeeService = new AttendeeService();
            SetButtonsByUsersProjectRole();
            btnBack.Content = new BackButton();
            lblMeetingName.Content += SelectedMeeting.Subject;
            lblMeetingHoldingTime.Content += SelectedMeeting.HoldingTime.ToString();
            txtMeetingDescription.Text = SelectedMeeting.Description;
            ltvAttendees.ItemsSource = attendeeService.GetNotAttendedMeetingAttendees(SelectedMeeting.Id);
            txtMeetingRecord.Text = SelectedMeeting.Record;
        }

        private void btnFinishMeeting_Click(object sender, RoutedEventArgs e) {
            Meeting meeting = PrepareMeetingForUpdate();
            meeting.FinishTime = DateTime.Now;
            MeetingService meetingService = new MeetingService();
            meetingService.UpdateMeeting(meeting);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedMeeting.Project);
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        private void SetButtonsByUsersProjectRole() {
            if (ProjectAuthorizer.UsersProjectRole.Name == "Član") {
                btnFinishMeeting.Visibility = Visibility.Collapsed;
                btnSave.Visibility = Visibility.Collapsed;

            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e) {
            Meeting meeting = PrepareMeetingForUpdate();
            meeting.FinishTime = null;
            MeetingService meetingService = new MeetingService();
            meetingService.UpdateMeeting(meeting);
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedMeeting.Project);
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        private Meeting PrepareMeetingForUpdate() {
            Meeting meeting = new Meeting {
                Id = SelectedMeeting.Id,
                Record = txtMeetingRecord.Text,
                Description = txtMeetingDescription.Text,
            };
            foreach (Attendee selectedAttendee in ltvAttendees.SelectedItems) {
                Attendee attendee = new Attendee {
                    TeamMemberUserId = selectedAttendee.TeamMemberUserId,
                    Attended = true,
                    MeetingId = selectedAttendee.MeetingId,
                };
                meeting.Attendees.Add(attendee);
            }
            return meeting;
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
