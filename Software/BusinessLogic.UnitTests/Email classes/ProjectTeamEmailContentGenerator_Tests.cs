using BusinessLogicLayer.Email_classes;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes {
    public class ProjectTeamEmailContentGenerator_Tests {

        public ProjectTeamEmailContentGenerator_Tests() {
            CultureInfo.CurrentCulture = new CultureInfo("hr-HR");
        }

        [Theory]
        [InlineData("MojProjekt")]
        [InlineData("P")]
        [InlineData("")]
        [InlineData("12345")]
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

        [Fact]
        public void GenerateHeader_MessageWasGenerated_ReturnsExpectedHeaderHtml() {
            // Arrange
            string expectedResult = "<header>" +
                                    " <h1> Poziv za pridruživanje projektu </h1>" +
                                    "</header>";

            var method = typeof(ProjectTeamEmailContentGenerator).GetMethod(
                "GenerateHeader",
                BindingFlags.NonPublic | BindingFlags.Instance
            );
            var emailContentGenerator = new ProjectTeamEmailContentGenerator("Test Project");

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }


        [Fact]
        public void GenerateBody_GivenProjectName_ReturnsExpectedBody() {
            // Arrange
            string projectName = "Test";
            string expectedResult = $"Poštovani, pozvani ste da se pridružite projektu {projectName}";

            var method = typeof(ProjectTeamEmailContentGenerator).GetMethod(
                "GenerateBody",
                BindingFlags.NonPublic | BindingFlags.Instance
            );
            var emailContentGenerator = new ProjectTeamEmailContentGenerator(projectName);

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GenerateFooter_ReturnsExpectedFooterHtml() {
            // Arrange
            string expectedResult = "<footer>" +
                                    "<br>" +
                                    "<b>S poštovanjem, projektni vođa</b>" +
                                    "<br><br>" +
                                    "</footer>";

            var method = typeof(ProjectTeamEmailContentGenerator).GetMethod(
                "GenerateFooter",
                BindingFlags.NonPublic | BindingFlags.Instance
            );
            var emailContentGenerator = new ProjectTeamEmailContentGenerator("Test Project");

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}
