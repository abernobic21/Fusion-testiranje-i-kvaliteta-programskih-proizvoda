using BusinessLogicLayer.Email_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes {
    public class ProjectTeamEmailContentGenerator_Tests {
        [Fact]
        public void GenerateEmailContent_GivenProjectName_ReturnsMessage() {
            //Arrange
            var projectName = "Projekt";
            ProjectTeamEmailContentGenerator projectTeamEmailContentGenerator = new ProjectTeamEmailContentGenerator(projectName);

            //Act
            var emailMessage = projectTeamEmailContentGenerator.GenerateEmailContent();

            //Assert
            Assert.IsType<MailMessage>(emailMessage);
        }

        [Fact]
        public void GenerateEmailContent_GivenProjectName_ReturnsMessageWithSubject() {
            //Arrange
            var projectName = "Projekt";
            ProjectTeamEmailContentGenerator projectTeamEmailContentGenerator = new ProjectTeamEmailContentGenerator(projectName);
            var expectedSubject = "Poziv na projekt";

            //Act
            var emailMessage = projectTeamEmailContentGenerator.GenerateEmailContent();

            //Assert
            Assert.Equal(expectedSubject, emailMessage.Subject);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Projekt123")]
        [InlineData("P")]
        public void GenerateEmailContent_GivenProjectName_ReturnsMessageWithBody(string projectName) {
            //Arrange
            ProjectTeamEmailContentGenerator projectTeamEmailContentGenerator = new ProjectTeamEmailContentGenerator(projectName);
            var expectedBody = "<html> <body>" +
                      "<header> <h1> Poziv za pridruživanje projektu </h1></header>" +
                      "Poštovani, pozvani ste da se pridružite projektu "+ projectName +
                      "<footer><br><b>S poštovanjem, projektni vođa</b><br><br></footer> " +
                      "</body></html>";
            //Act
            var emailMessage = projectTeamEmailContentGenerator.GenerateEmailContent();

            //Assert
            Assert.Equal(expectedBody, emailMessage.Body);
        }
    }
}
