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
                () => Assert.NotEmpty(returnedScheduledMeetings),
                ()=>Assert.Equal(projectId, returnedScheduledMeetings[0].ProjectId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetScheaduledMeetingsByProjectId_GivenProjectWithoutScheduledMeetings_ReturnsEmptyList()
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

        [Fact]
        public void GetFinishedMeetingsByProjectId_GivenProjectWithFinishedMeetings_ReturnsFinishedMeetingsForGivenProject()
        {
            //Arrange
            int projectId = 1;
            List<Meeting> returnedFinishedMeetings;

            //Act
            returnedFinishedMeetings = GetFinishedMeetingsByProjectId(projectId);

            //Assert
            Action[] actions =
            {
                () => Assert.Single(returnedFinishedMeetings),
                ()=>Assert.Equal(projectId, returnedFinishedMeetings[0].ProjectId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetFinishedMeetingsByProjectId_GivenProjectWithoutFinishedMeetings_ReturnsEmptyList()
        {
            //Arrange
            int projectId = 2;
            List<Meeting> returnedFinishedMeetings;

            //Act
            returnedFinishedMeetings = GetFinishedMeetingsByProjectId(projectId);

            //Assert
            Assert.Empty(returnedFinishedMeetings);
        }

        private List<Meeting> GetFinishedMeetingsByProjectId(int projectId)
        {
            List<Meeting> meetings;
            using (var repository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(repository);
                meetings = meetingService.GetFinishedMeetingsByProjectId(projectId);
            }
            return meetings;
        }

        [Fact]
        public void RemoveMeeting_GivenValidMeeting_ReturnsOneAffectedRow()
        {
            //Arrange
            Meeting meeting = new Meeting
            {
                Id = 2
            };
            int affectedRows;
            int expectedAffectedRows = 1;

            //Act
            affectedRows = RemoveMeeting(meeting);

            //Assert
            Assert.Equal(expectedAffectedRows, affectedRows);
        }

        [Fact]
        public void RemoveMeeting_GivenInvalidMeeting_ReturnsZeroffectedRows()
        {
            //Arrange
            Meeting meeting = new Meeting
            {
                Id = 55
            };
            int affectedRows;
            int expectedAffectedRows = 0;

            //Act
            affectedRows = RemoveMeeting(meeting);

            //Assert
            Assert.Equal(expectedAffectedRows, affectedRows);
        }

        private int RemoveMeeting(Meeting meeting)
        {
            int affectedRows;
            using (var repository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(repository);
                affectedRows = meetingService.RemoveMeeting(meeting);
            }
            return affectedRows;
        }

        [Fact]
        public void UpdateMeeting_GivenExistingMeeting_ReturnsOneAffectedRow()
        {
            //Arrange
            Meeting meeting = new Meeting
            {
                Id = 2,
                Subject = "Izmijenjen naziv",
                ProjectId = 2
            };
            int affectedRows;

            //Act
            affectedRows = UpdateMeeting(meeting);

            //Assert
            Assert.Equal(1, affectedRows);
        }

        [Fact]
        public void UpdateMeeting_GivenNonexistentMeeting_ReturnsZeroAffectedRows()
        {
            //Arrange
            Meeting meeting = new Meeting
            {
                Id = 55,
                Subject = "Izmijenjen naziv",
                ProjectId = 2
            };
            int affectedRows;

            //Act
            affectedRows = UpdateMeeting(meeting);

            //Assert
            Assert.Equal(0, affectedRows);
        }

        private int UpdateMeeting(Meeting meeting)
        {
            int affectedRows;
            using (var repository = new MeetingRepository())
            {
                MeetingService meetingService = new MeetingService(repository);
                affectedRows = meetingService.UpdateMeeting(meeting);
            }
            return affectedRows;
        }
    }
}
