using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services
{
    public class AttendeeSerivce_Tests
    {
        public AttendeeSerivce_Tests()
        {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetNotAttendedMeetingAttendees_GivenValidMeetingWithNotAttendedUsers_ReturnsNotAttendedUsers()
        {
            //Arrange 
            int meetingId = 1;
            List<Attendee> attendees;

            //Act 
            attendees = GetNotAttendedMeetingAttendees(meetingId);

            //Assert
            Action[] actions =
            {
                () => Assert.NotEmpty(attendees),
                () => Assert.Equal(meetingId, attendees[0].MeetingId)
            };
            Assert.Multiple(actions);

        }

        [Fact]
        public void GetNotAttendedMeetingAttendees_GivenValidMeetingWithAllUsersAttended_ReturnsEmptyList()
        {
            //Arrange 
            int meetingId = 3;
            List<Attendee> attendees;

            //Act 
            attendees = GetNotAttendedMeetingAttendees(meetingId);

            //Assert
            Assert.Empty(attendees);

        }

        private List<Attendee> GetNotAttendedMeetingAttendees(int meetingId)
        {
            List<Attendee> attendees;
            using (var repository = new AttendeeRepository())
            {
                AttendeeService attendeeService = new AttendeeService(repository);
                attendees = attendeeService.GetNotAttendedMeetingAttendees(meetingId);
            }
            return attendees;
        }
    }
}
