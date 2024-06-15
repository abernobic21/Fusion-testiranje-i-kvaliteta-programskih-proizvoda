using BusinessLogicLayer.Email_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes {
    public class AccountLockedEmailContentGenerator_Tests {

        [Fact]
        public void AccountLockedEmailContentGenerator_GivenClassExists() {
            //Act
            AccountLockedEmailContentGenerator accountLockedEmailGenerator = new AccountLockedEmailContentGenerator();
        }

        [Fact]
        public void GenerateHeader_GivenMessageWasGenerated_ReturnsExpectedHeaderHtml() {
            // Arrange
            string expectedResult = "<header>" +
                                    " <h1> Vaš korisnički račun je blokiran </h1>" +
                                    "</header>";

            var method = typeof(AccountLockedEmailContentGenerator).GetMethod("GenerateHeader", BindingFlags.NonPublic | BindingFlags.Instance);

            var emailContentGenerator = new AccountLockedEmailContentGenerator();

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GenerateBody_GivenConfirmationCode_ReturnsExpectedBody() {
            // Arrange
            string expectedResult = "Zbog više neuspješnih pokušaja prijave Vaš račun je blokran. Za aktivaciju računa kontaktirajte <a href='mailto:fusion.project.management.app@gmail.com'>fusion.project.management.app@gmail.com</a>.";

            var method = typeof(AccountLockedEmailContentGenerator).GetMethod("GenerateBody", BindingFlags.NonPublic | BindingFlags.Instance
                                                         );
            var emailContentGenerator = new AccountLockedEmailContentGenerator();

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

            var method = typeof(AccountLockedEmailContentGenerator).GetMethod("GenerateFooter", BindingFlags.NonPublic | BindingFlags.Instance);
            var emailContentGenerator = new AccountLockedEmailContentGenerator();

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]

        public void GenerateEmailContent_GivenConfirmationCode_ReturnsEmailContent() {
            //Arrange
            string expectedEmailContent = "<html> <body>" +
                      "<header> <h1> Vaš korisnički račun je blokiran </h1></header>" +
                      "Zbog više neuspješnih pokušaja prijave Vaš račun je blokran. Za aktivaciju računa kontaktirajte <a href='mailto:fusion.project.management.app@gmail.com'>fusion.project.management.app@gmail.com</a>." +
                      "<footer><br><b>Vaš Fusion.</b><br><br></footer> " +
                      "</body></html>";
            var emailContentGenerator = new AccountLockedEmailContentGenerator();

            //Act
            var result = emailContentGenerator.GenerateEmailContent();

            //Assert
            Action[] actions = {
                () => Assert.Equal("Blokirani račun",result.Subject),
                () => Assert.Equal(expectedEmailContent, result.Body),
                () => Assert.True(result.IsBodyHtml)
            };

            Assert.Multiple(actions);
        }
    }
}
