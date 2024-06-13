using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services
{
    public class MeetingService_Tests
    {
        public MeetingService_Tests()
        {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void AddMeeting_GivenValidMeeting_ReturnsOneAffectedRow()
        {
            //Arrange
            Meeting meeting = new Meeting
            {
                ProjectId = 1,
                Subject = "Probni sastanak",
                Description = "opis",
                HoldingTime = DateTime.UtcNow
            };
            int affectedRows;
            int expectedAffectedRows = 1;

            //Act
            affectedRows = AddMeeting(meeting);

            //Assert
            Assert.Equal(expectedAffectedRows, affectedRows);
        }

        private int AddMeeting(Meeting meeting)
        {
            int affectedRows;
            using (var repository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(repository);
                affectedRows = meetingService.AddMeeting(meeting);
            }
            return affectedRows;
        }

        [Fact]
        public void GetScheaduledMeetingsByProjectId_GivenProjectWithScheduledMeetings_ReturnsScheduledMeetingsForGivenProject()
        {
            //Arrange
            int projectId = 2;
            List<Meeting> returnedScheduledMeetings;

            //Act
            returnedScheduledMeetings = GetScheaduledMeetingsByProjectId(projectId);

            //Assert
            Action[] actions =
            {
                () => Assert.Single(returnedScheduledMeetings),
                ()=>Assert.Equal(projectId, returnedScheduledMeetings[0].ProjectId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetScheaduledMeetingsByProjectId_GivenProjectWithoutScheduledMeetings_ReturnsScheduledMeetingsForGivenProject()
        {
            //Arrange
            int projectId = 55;
            List<Meeting> returnedScheduledMeetings;

            //Act
            returnedScheduledMeetings = GetScheaduledMeetingsByProjectId(projectId);

            //Assert
            Assert.Empty(returnedScheduledMeetings);
        }

        private List<Meeting> GetScheaduledMeetingsByProjectId(int projectId)
        {
            List<Meeting> meetings;
            using (var repository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(repository);
                meetings = meetingService.GetScheaduledMeetingsByProjectId(projectId);
            }
            return meetings;
        }
    }
}
