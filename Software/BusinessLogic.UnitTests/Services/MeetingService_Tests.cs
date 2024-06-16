using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BusinessLogic.UnitTests.Services
{
    public class MeetingService_Tests
    {
        [Fact]
        public void AddMeeting_MeetingSuccessfullyAdded_Returns1()
        {
            // Arrange
            var meeting = new Meeting { Id = 1 };
            var rowsAffected = 1;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.Add(meeting)).Returns(rowsAffected);

            var meetingService = new MeetingService(meetingRepository);

            // Act

            var result = meetingService.AddMeeting(meeting);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void AddMeeting_FailedToAddAMeeting_Returns0()
        {
            // Arrange
            var meeting = new Meeting { Id = 1 };
            var rowsAffected = 0;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.Add(meeting)).Returns(rowsAffected);

            var meetingService = new MeetingService(meetingRepository);

            // Act

            var result = meetingService.AddMeeting(meeting);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void GetScheaduledMeetingsByProjectId_GivenInvalidProjectId_ReturnsEmptyList()
        {
            // Arrange
            var meetings = new List<Meeting>();
            int projectId = -3;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetScheaduledMeetingsByProjectId(projectId)).Returns(meetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetScheaduledMeetingsByProjectId(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetScheaduledMeetingsByProjectId_GivenValidProjectIdWithoutMeetings_ReturnsEmptyList()
        {
            // Arrange
            var meetings = new List<Meeting>();
            int projectId = 1;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetScheaduledMeetingsByProjectId(projectId)).Returns(meetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetScheaduledMeetingsByProjectId(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetScheaduledMeetingsByProjectId_GivenValidProjectIdWithScheduledMeetings_ReturnsListOfMeetings()
        {
            // Arrange
            int projectId = 1;
            var meeting1 = new Meeting { Id = 1, HoldingTime = DateTime.Now, ProjectId = projectId };
            var meeting2 = new Meeting { Id = 2, HoldingTime = DateTime.Now, ProjectId = projectId };
            var meetings = new List<Meeting> { meeting1, meeting2 };

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetScheaduledMeetingsByProjectId(projectId)).Returns(meetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetScheaduledMeetingsByProjectId(projectId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(meeting1, result),
                () => Assert.Contains(meeting2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetFinishedMeetingsByProjectId_GivenInvalidProjectId_ReturnsEmptyList()
        {
            // Arrange
            var finishedMeetings = new List<Meeting>();
            int projectId = -3;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetFinishedMeetingsByProjectId(projectId)).Returns(finishedMeetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetFinishedMeetingsByProjectId(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedMeetingsByProjectId_GivenProjectIdWithoutFinishedMeetings_ReturnsEmptyList()
        {
            // Arrange
            int projectId = 1;
            var meeting1 = new Meeting { Id = 1, FinishTime = null, ProjectId = projectId };
            var scheduledMeetings = new List<Meeting> { meeting1 };
            var finishedMeetings = new List<Meeting>();

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetFinishedMeetingsByProjectId(projectId)).Returns(finishedMeetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetFinishedMeetingsByProjectId(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedMeetingsByProjectId_GivenProjectIdWithFinishedMeetings_ReturnsListOfMeetings()
        {
            // Arrange
            int projectId = 1;
            var meeting1 = new Meeting { Id = 1, FinishTime = DateTime.UtcNow, ProjectId = projectId };
            var meeting2 = new Meeting { Id = 2, FinishTime = DateTime.UtcNow, ProjectId = projectId };
            var finishedMeetings = new List<Meeting> { meeting1, meeting2 };

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetFinishedMeetingsByProjectId(projectId)).Returns(finishedMeetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetFinishedMeetingsByProjectId(projectId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(meeting1, result),
                () => Assert.Contains(meeting2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void RemoveMeeting_FailedToRemoveAMeeting_Returns0()
        {
            // Arrange
            var meeting = new Meeting { Id = 1 };
            var rowsAffected = 0;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.Remove(meeting)).Returns(rowsAffected);

            var meetingService = new MeetingService(meetingRepository);

            // Act
            var result = meetingService.RemoveMeeting(meeting);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void RemoveMeeting_MeetingSuccessfullyRemoved_Returns1()
        {
            // Arrange
            var meeting = new Meeting { Id = 1 };
            var rowsAffected = 1;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.Remove(meeting)).Returns(rowsAffected);

            var meetingService = new MeetingService(meetingRepository);

            // Act
            var result = meetingService.RemoveMeeting(meeting);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void UpdateMeeting_FailedToUpdateAMeeting_Returns0()
        {
            // Arrange
            var meeting = new Meeting { Id = 1 };
            var rowsAffected = 0;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.Update(meeting)).Returns(rowsAffected);

            var meetingService = new MeetingService(meetingRepository);

            // Act
            var result = meetingService.UpdateMeeting(meeting);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void UpdateMeeting_MeetingSuccessfullyUpdated_Returns1()
        {
            // Arrange
            var meeting = new Meeting { Id = 1 };
            var rowsAffected = 1;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.Update(meeting)).Returns(rowsAffected);

            var meetingService = new MeetingService(meetingRepository);

            // Act
            var result = meetingService.UpdateMeeting(meeting);

            //Arrange
            Assert.Equal(1, result);
        }


        [Fact]
        public void GetAllIncomingMeetingsByUserId_GivenInvalidUserId_ReturnsEmptyList()
        {
            // Arrange
            var meetings = new List<Meeting>();
            int userId = -3;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetAllIncomingMeetingsByUserId(userId)).Returns(meetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetAllIncomingMeetingsByUserId(userId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetAllIncomingMeetingsByUserId_GivenValidUserButWithoutMeetings_ReturnsEmptyList()
        {
            // Arrange
            var meetings = new List<Meeting>();
            int userId = 1;

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetAllIncomingMeetingsByUserId(userId)).Returns(meetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetAllIncomingMeetingsByUserId(userId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetAllIncomingMeetingsByUserId_GivenValidUserIdWithIncomingMeetings_ReturnsListOfMeetings()
        {
            // Arrange
            var user = new Attendee { MeetingId = 1, TeamMemberProjectId = 1, TeamMemberUserId = 1 };
            var attendees = new List<Attendee> { user };
            var meeting1 = new Meeting { Id = 1, HoldingTime = DateTime.Now, Attendees = attendees };
            var meetings = new List<Meeting> { meeting1 };

            var meetingRepository = A.Fake<IMeetingRepository>();
            A.CallTo(() => meetingRepository.GetAllIncomingMeetingsByUserId(user.TeamMemberUserId)).Returns(meetings.AsQueryable());

            var meetingService = new MeetingService(meetingRepository);

            //	Act
            var result = meetingService.GetAllIncomingMeetingsByUserId(user.TeamMemberUserId);

            // Assert
            Assert.Contains(meeting1, result);
        }
    }
}
