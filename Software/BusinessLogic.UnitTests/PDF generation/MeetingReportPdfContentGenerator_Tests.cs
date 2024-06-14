using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.PDF_generation {
    public class MeetingReportPdfContentGenerator_Tests {

        [Fact]
        public void GenerateAttendeesTable_GivenAttendeesExist_ReturnAttendeesTableHtml() {
            // Arrange
            var meeting = new Meeting {
                Id = 1
             };

            string username1 = "attendee1";
            string username2 = "attendee2";

            var attendees = new List<Attendee> {
                new Attendee { TeamMember = new TeamMember{ User = new User{ Username = username1 } }, Attended = true },
                new Attendee { TeamMember = new TeamMember{ User = new User{ Username = username2 } } }
            }.AsQueryable();

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            A.CallTo(() => attendeeRepository.GetAllMeetingAttendees(meeting.Id)).Returns(attendees);

            var attendeeService = new AttendeeService(attendeeRepository);

            var meetingReportPdfContentGenerator = new MeetingReportPdfContentGenerator(meeting, attendeeService);

            var method = typeof(MeetingReportPdfContentGenerator).GetMethod(
              "GenerateAttendeesTable",
              BindingFlags.NonPublic | BindingFlags.Instance
          );

            string expectedHtmlContent = "<div class=\"text-center\"><b>Evidencija članova</b></div><br><table class=\"horizontal-center\"><tbody><tr><td>" + username1 + "</td><td>Prisustovao</td></tr><tr><td>" + username2 + "</td><td>Nije prisustovao</td></tr></tbody></table>";

            //Act

            var htmlContent = (string)method.Invoke(meetingReportPdfContentGenerator, null);


            //Assert
            Assert.Equal(expectedHtmlContent, htmlContent);
        }


        [Theory]
        [InlineData("Record")]
        [InlineData("Record with multiple words. And sentences.")]
        [InlineData("")]
        public void GenerateReport_ReportExists_ReturnsReportHtmlContent(string record) {
            // Arrange
            var meeting = new Meeting {
                Record = record
            };

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            var attendeeService = new AttendeeService(attendeeRepository);

            var meetingReportPdfContentGenerator = new MeetingReportPdfContentGenerator(meeting, attendeeService);

            var method = typeof(MeetingReportPdfContentGenerator).GetMethod(
               "GenerateReport",
               BindingFlags.NonPublic | BindingFlags.Instance
           );

            var expectedHtmlContent = "<br><br><br><span style='white-space: pre-line;'><b>Zapisnik: </b><br>" + meeting.Record + " </span><br><br><br><br>";


            // Act
            var result = (string)method.Invoke(meetingReportPdfContentGenerator, null);


            // Assert
            Assert.Equal(expectedHtmlContent, result);
        }

        [Fact]
        public void GenerateReport_LongWordReport_ReturnsReportHtmlContent() {
            // Arrange
            var meeting = new Meeting {
                Record = "Loooooooooooooooooooooooooooooooooooooooooooooooong"
            };

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            var attendeeService = new AttendeeService(attendeeRepository);

            var meetingReportPdfContentGenerator = new MeetingReportPdfContentGenerator(meeting, attendeeService);

            var method = typeof(MeetingReportPdfContentGenerator).GetMethod(
               "GenerateReport",
               BindingFlags.NonPublic | BindingFlags.Instance
           );

            var expectedHtmlContent = "<br><br><br><span style='white-space: pre-line;'><b>Zapisnik: </b><br>" + meeting.Record.Substring(0, 50) + "<br> " + meeting.Record.Substring(50, meeting.Record.Length - 50) + " </span><br><br><br><br>";


            // Act
            var result = (string)method.Invoke(meetingReportPdfContentGenerator, null);


            // Assert
            Assert.Equal(expectedHtmlContent, result);
        }

        [Theory]
        [InlineData("Subject", "Description", "2021-06-01 12:00:00", "2021-06-01 13:00:00")]
        [InlineData("Subject with multiple words. And sentences.", "Description", "2021-06-01 12:00:00", "2021-06-01 13:00:00")]
        [InlineData("Subject", "" , "2021-06-01 12:00:00", "2021-06-01 13:00:00")]
        [InlineData("LooooooooooooooooooooooooooooooooooooooooooSubject", "Description", "2021-06-01 12:00:00", "2021-06-01 13:00:00")]
        public void GenerateBasicInfoContent_GivenContentIsGenerated_ReturnsBasicInfoHtmlContent(string subject, string description, DateTime holdingTime, DateTime finishTime) {
            // Arrange
            var meeting = new Meeting {
                Subject = subject,
                Description = description,
                HoldingTime = holdingTime,
                FinishTime = finishTime
            };

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            var attendeeService = new AttendeeService(attendeeRepository);

            var meetingReportPdfContentGenerator = new MeetingReportPdfContentGenerator(meeting, attendeeService);

            var method = typeof(MeetingReportPdfContentGenerator).GetMethod(
               "GenerateBasicInfoContent",
               BindingFlags.NonPublic | BindingFlags.Instance
           );

            var expectedHtmlContent = "<span><b>Naziv sastanka: </b>" + meeting.Subject + "</span><br> <br><span><b>Opis sastanka: </b>" + meeting.Description + " </span><br> <br><span><b>Vrijeme početka sastanka: </b>" + meeting.HoldingTime.ToString() + "</span><br> <br><span><b>Vrijeme završetka sastanka: </b>" + meeting.FinishTime.Value.ToString() + "</span><br> <br>";


            // Act
            var result = (string)method.Invoke(meetingReportPdfContentGenerator, null);


            // Assert
            Assert.Equal(expectedHtmlContent, result);
        }

        [Fact]
        public void GenerateBasicInfoContent_GivenLongDescription_ReturnsBasicInfoHtmlContent() {
            // Arrange
            var meeting = new Meeting {
                Subject = "Subject",
                Description = "LooooooooooooooooooooooooooooooooooooooooooooooDescription",
                HoldingTime = new DateTime(2000, 1, 1, 12, 0, 0),
                FinishTime = new DateTime(2000, 1, 1, 13, 0, 0),
            };

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            var attendeeService = new AttendeeService(attendeeRepository);

            var meetingReportPdfContentGenerator = new MeetingReportPdfContentGenerator(meeting, attendeeService);

            var method = typeof(MeetingReportPdfContentGenerator).GetMethod(
               "GenerateBasicInfoContent",
               BindingFlags.NonPublic | BindingFlags.Instance
           );

            var expectedHtmlContent = "<span><b>Naziv sastanka: </b>" + meeting.Subject + "</span><br> <br><span><b>Opis sastanka: </b>" + meeting.Description.Substring(0, 50) + "<br> " + meeting.Description.Substring(50, meeting.Description.Length - 50) + " </span><br> <br><span><b>Vrijeme početka sastanka: </b>" + meeting.HoldingTime.ToString() + "</span><br> <br><span><b>Vrijeme završetka sastanka: </b>" + meeting.FinishTime.Value.ToString() + "</span><br> <br>";


            // Act
            var result = (string)method.Invoke(meetingReportPdfContentGenerator, null);


            // Assert
            Assert.Equal(expectedHtmlContent, result);
        }

        [Fact]
        public void GenerateBasicInfoContent_GivenFinishTimeIsNull_ReturnsBasicInfoHtmlContent() {
            // Arrange
            var meeting = new Meeting {
                Subject = "Subject",
                Description = "Description",
                HoldingTime = new DateTime(2000, 1, 1, 12, 0, 0),
                FinishTime = null,
            };

            var attendeeRepository = A.Fake<IAttendeeRepository>();
            var attendeeService = new AttendeeService(attendeeRepository);

            var meetingReportPdfContentGenerator = new MeetingReportPdfContentGenerator(meeting, attendeeService);

            var method = typeof(MeetingReportPdfContentGenerator).GetMethod(
               "GenerateBasicInfoContent",
               BindingFlags.NonPublic | BindingFlags.Instance
           );

            var expectedHtmlContent = "<span><b>Naziv sastanka: </b>" + meeting.Subject + "</span><br> <br><span><b>Opis sastanka: </b>" + meeting.Description + " </span><br> <br><span><b>Vrijeme početka sastanka: </b>" + meeting.HoldingTime.ToString() + "</span><br> <br>";


            // Act
            var result = (string)method.Invoke(meetingReportPdfContentGenerator, null);


            // Assert
            Assert.Equal(expectedHtmlContent, result);
        }
    }
}
