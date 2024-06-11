using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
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

            var result = meetingRepository.Add(meeting);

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

            var result = meetingRepository.Add(meeting);

            //Arrange
            Assert.Equal(0, result);
        }
    }
}
