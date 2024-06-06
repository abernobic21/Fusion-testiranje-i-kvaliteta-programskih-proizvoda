using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using PresentationLayer.UserControls;
using System;
using System.Collections.Generic;
using System.Windows;
namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for CreateMeetingUserControl.xaml
    /// <Author> Karlo Miloš </Author> 
    /// </summary>
    public partial class CreateMeetingUserControl : System.Windows.Controls.UserControl
    {
        private Project SelectedProject;
        public CreateMeetingUserControl(Project selectedProject)
        {
            InitializeComponent();
            SelectedProject = selectedProject;
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            dtpDateTime.Minimum = DateTime.Now;
            List<TeamMember> teamMembers;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMembers = teamMemberService.GetTeamMembersByProjectId(SelectedProject.Id);
            }
            ltvAttendees.ItemsSource = teamMembers;
            btnBack.Content = new BackButton();
        }

        private void btnAddMeeting_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ValidateMeetingData();
            }
            catch (BusinessLogicLayer.Exceptions.ValidationException ex)
            {
                lblExceptionMessage.Content = ex.Info;
                return;
            }
            if (ltvAttendees.SelectedItems.Count > 0)
            {
                Meeting newMeeting = CreateNewMeeting();
                AddAttendeesToCreatedMeeting(newMeeting);
                SaveMeeting(newMeeting);
                ChangeContent();
            }
        }

        private Meeting CreateNewMeeting()
        {
            return new Meeting
            {
                ProjectId = SelectedProject.Id,
                Subject = txtMeetingName.Text,
                Description = txtMeetingDescription.Text,
                HoldingTime = dtpDateTime.Value.HasValue ? (DateTime)dtpDateTime.Value : default(DateTime),
            };
        }

        private void AddAttendeesToCreatedMeeting(Meeting newMeeting)
        {
            foreach (TeamMember member in ltvAttendees.SelectedItems)
            {
                Attendee attendee = new Attendee
                {
                    Meeting = newMeeting,
                    TeamMemberUserId = member.UserId,
                    TeamMemberProjectId = SelectedProject.Id,
                    Attended = false,
                };
                newMeeting.Attendees.Add(attendee);
            }
        }

        private void SaveMeeting(Meeting newMeeting)
        {
            using (var meetingRepository = new MeetingRepository())
            {
                var meetingService = new MeetingService(meetingRepository);
                meetingService.AddMeeting(newMeeting);
            }
        }

        private void ChangeContent()
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

        private void ValidateMeetingData()
        {
            bool dataEntered = true;

            if (txtMeetingName.Text == "")
            {
                dataEntered = false;
            }
            else if (txtMeetingName.Text.Length < 5)
            {
                throw new BusinessLogicLayer.Exceptions.ValidationException("Naziv treba biti informativan. Unesite barem 5 znakova.");
            }


            if (!dtpDateTime.Value.HasValue)
                dataEntered = false;

            if (!dataEntered)
            {
                throw new BusinessLogicLayer.Exceptions.ValidationException("Niste unijeli sve potrebne podatke!");
            }

            bool attendeesInvited = ltvAttendees.SelectedItems.Count > 0;

            if (!attendeesInvited)
            {
                throw new BusinessLogicLayer.Exceptions.ValidationException("Niste pozvali niti jednog člana projekta!");
            }

            if (ltvAttendees.SelectedIndex == 0 && ltvAttendees.SelectedItems.Count == 1)
            {
                throw new BusinessLogicLayer.Exceptions.ValidationException("Na sastanak ne možete pozvati samo sebe!");
            }
        }

        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            try
            {
                var mainUserControl = mainWindow.contentControl.Content as MainUserControl;
                mainUserControl.contentControl.Content = new MeetingsManagementUserControl(SelectedProject);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.ToString());
            }
        }

    }
}
