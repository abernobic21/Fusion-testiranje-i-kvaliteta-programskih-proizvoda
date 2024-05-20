using BusinessLogicLayer.Exceptions;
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
using System.Xml.Linq;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for CreateMeetingUserControl.xaml
    /// <Author> Karlo Miloš </Author> 
    /// </summary>
    public partial class CreateMeetingUserControl : UserControl {
        private Project SelectedProject;
        public CreateMeetingUserControl(Project selectedProject) {
            InitializeComponent();
            SelectedProject = selectedProject;        
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            dtpDateTime.Minimum = DateTime.Now;
            TeamMemberService teamMemberService = new TeamMemberService();
            List<TeamMember> teamMembers = teamMemberService.GetTeamMembersByProjectId(SelectedProject.Id);
            ltvAttendees.ItemsSource = teamMembers;
            btnBack.Content = new BackButton();
        }

        private void btnAddMeeting_Click(object sender, RoutedEventArgs e) {
            try {
                ValidateMeetingData();
            } catch (ValidationException ex) {
                lblExceptionMessage.Content = ex.Info;
                return;
            }
            if (ltvAttendees.SelectedItems.Count > 0) {
                Meeting newMeeting = new Meeting {
                    ProjectId = SelectedProject.Id,
                    Subject = txtMeetingName.Text,
                    Description = txtMeetingDescription.Text,
                    HoldingTime = dtpDateTime.Value.HasValue ? (DateTime)dtpDateTime.Value : default(DateTime),
                };
                foreach (TeamMember member in ltvAttendees.SelectedItems) {
                    Attendee attendee = new Attendee {
                        Meeting = newMeeting,
                        TeamMemberUserId = member.UserId,
                        TeamMemberProjectId = SelectedProject.Id,
                        Attended = false,
                    };
                    newMeeting.Attendees.Add(attendee);
                }
                MeetingService meetingService = new MeetingService();
                meetingService.AddMeeting(newMeeting);
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                try {
                    var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                    mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedProject);
                } catch (Exception ex) {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void ValidateMeetingData() {
            bool dataEntered = true;

            if (txtMeetingName.Text == "")
                dataEntered = false;
            if (!dtpDateTime.Value.HasValue)
                dataEntered = false;

            if (!dataEntered) {
                throw new ValidationException("Niste unijeli sve potrebne podatke!");
            }

            bool attendeesInvited = ltvAttendees.SelectedItems.Count > 0;

            if (!attendeesInvited) {
                throw new ValidationException("Niste pozvali niti jednog člana projekta!");
            }
        }

        private void btnReturn_Click(object sender, RoutedEventArgs e) {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    }
}
