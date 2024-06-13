using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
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
    }
}
