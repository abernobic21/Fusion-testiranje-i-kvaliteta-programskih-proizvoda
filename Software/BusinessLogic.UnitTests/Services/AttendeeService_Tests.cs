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
    public class AttendeeService_Tests
    {
        [Fact]
        public void GetNotAttendedMeetingAttendees_GivenInvalidMeetingId_ReturnsEmptyList()
        {
            // Arrange
            var attendees = new List<Attendee>();
            int projectId = -3;

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            A.CallTo(() => attendeeRepository.GetNotAttendedMeetingAttendees(projectId)).Returns(attendees.AsQueryable());

            var attendeeService = new AttendeeService(attendeeRepository);

            //	Act
            var result = attendeeService.GetNotAttendedMeetingAttendees(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetNotAttendedMeetingAttendees_ValidMeetingIdButEveryoneAttended_ReturnsEmptyList()
        {
            // Arrange
            var notAttendedAttendees = new List<Attendee>();
            int projectId = 1;

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            A.CallTo(() => attendeeRepository.GetNotAttendedMeetingAttendees(projectId)).Returns(notAttendedAttendees.AsQueryable());

            var attendeeService = new AttendeeService(attendeeRepository);

            //	Act
            var result = attendeeService.GetNotAttendedMeetingAttendees(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetNotAttendedMeetingAttendees_ValidMeetingIdWithNotAttendedAttendees_ReturnsListWithNotAttendedAttendees()
        {
            // Arrange
            var attendee = new Attendee { Attended = false, TeamMemberProjectId = 1 };
            var notAttendedAttendees = new List<Attendee> { attendee };
            int projectId = 1;

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            A.CallTo(() => attendeeRepository.GetNotAttendedMeetingAttendees(projectId)).Returns(notAttendedAttendees.AsQueryable());

            var attendeeService = new AttendeeService(attendeeRepository);

            //	Act
            var result = attendeeService.GetNotAttendedMeetingAttendees(projectId);

            // Assert
            Assert.Contains(attendee, result);
        }

        [Fact]
        public void GetAllMeetingAttendees_GivenInvalidMeetingId_ReturnsEmptyList()
        {
            // Arrange
            var attendees = new List<Attendee>();
            int projectId = -3;

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            A.CallTo(() => attendeeRepository.GetAllMeetingAttendees(projectId)).Returns(attendees.AsQueryable());

            var attendeeService = new AttendeeService(attendeeRepository);

            //	Act
            var result = attendeeService.GetAllMeetingAttendees(projectId);

            // Assert
            Assert.Empty(attendees);
        }

        [Fact]
        public void GetAllMeetingAttendees_GivenValidMeetingId_ReturnsListOfAttendees()
        {
            // Arrange
            var attendee1 = new Attendee { MeetingId = 1 };
            var attendee2 = new Attendee { MeetingId = 1 };
            var attendees = new List<Attendee> { attendee1, attendee2 };
            int projectId = 1;

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            A.CallTo(() => attendeeRepository.GetAllMeetingAttendees(projectId)).Returns(attendees.AsQueryable());

            var attendeeService = new AttendeeService(attendeeRepository);

            //	Act
            var result = attendeeService.GetAllMeetingAttendees(projectId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(attendee1, result),
                () => Assert.Contains(attendee2, result)
            };

            Assert.Multiple(actions);
        }
    }
}
