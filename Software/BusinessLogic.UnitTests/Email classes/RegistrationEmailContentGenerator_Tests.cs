using BusinessLogicLayer.Email_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes {
    public class RegistrationEmailContentGenerator_Tests {

        [Fact]

        public void GenerateEmailContent_GivenConfirmationCode_ReturnsEmailContent() {
            //Arrange
            string confirmationCode = "123456";

            string expectedEmailContent = "<html> <body>" +
                      "<header> <h1> Registracijski kod </h1></header>" +
                      "Vaš kod je " + confirmationCode +
                      "<footer><br><b>Vaš Fusion.</b><br><br></footer> " +
                      "</body></html>";
            var registrationEmailContentGenerator = new RegistrationEmailContentGenerator(confirmationCode);

            //Act
            var result = registrationEmailContentGenerator.GenerateEmailContent();

            //Assert
            Action[] actions = {
                () => Assert.Equal("Registracijski kod",result.Subject),
                () => Assert.Equal(expectedEmailContent, result.Body),
                () => Assert.True(result.IsBodyHtml)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GenerateHeader_GivenMessageWasGenerated_ReturnsExpectedHeaderHtml() {
            // Arrange
            string confirmationCode = "123456";
            string expectedResult = "<header>" +
                                    " <h1> Registracijski kod </h1>" +
                                    "</header>";

            var method = typeof(RegistrationEmailContentGenerator).GetMethod(
                               "GenerateHeader",
                                              BindingFlags.NonPublic | BindingFlags.Instance
                                                         );
            var emailContentGenerator = new RegistrationEmailContentGenerator(confirmationCode);

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GenerateBody_GivenConfirmationCode_ReturnsExpectedBody() {
            // Arrange
            string confirmationCode = "123456";
            string expectedResult = $"Vaš kod je {confirmationCode}";

            var method = typeof(RegistrationEmailContentGenerator).GetMethod(
                               "GenerateBody",
                                              BindingFlags.NonPublic | BindingFlags.Instance
                                                         );
            var emailContentGenerator = new RegistrationEmailContentGenerator(confirmationCode);

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GenerateFooter_GivenMessageWasGenerated_ReturnsExpectedFooter() {
            // Arrange
            string expectedResult = "<footer>" +
                                    "<br>" +
                                    "<b>Vaš Fusion.</b>" +
                                    "<br><br>" +
                                    "</footer>";

            var method = typeof(RegistrationEmailContentGenerator).GetMethod(
                                              "GenerateFooter",
                                                                                           BindingFlags.NonPublic | BindingFlags.Instance
                                                                                                                                                   );
            var emailContentGenerator = new RegistrationEmailContentGenerator("123456");

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}
