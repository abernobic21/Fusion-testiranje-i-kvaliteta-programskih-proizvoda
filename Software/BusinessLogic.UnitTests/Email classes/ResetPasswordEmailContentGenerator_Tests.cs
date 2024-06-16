using BusinessLogicLayer.Email_classes;
using System.Reflection;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes
{
    public class ResetPasswordEmailContentGenerator_Tests
    {
        [Fact]
        public void GenerateEmailContent_GivenConfirmationCode_ReturnsEmailContent()
        {
            // Arrange
            string confirmationCode = "123456";

            string expectedEmailContent = "<html> <body>" +
                      "<header> <h1>Kod za promjenu lozinke</h1></header>" +
                      "Vaš kod je " + confirmationCode +
                      "<footer><br><b>Vaš Fusion.</b><br><br></footer> " +
                      "</body></html>";
            var emailContentGenerator = new ResetPasswordEmailContentGenerator(confirmationCode);

            // Act
            var result = emailContentGenerator.GenerateEmailContent();

            // Assert
            Assert.Equal("Kod za promjenu lozinke", result.Subject);
            Assert.Equal(expectedEmailContent, result.Body);
            Assert.True(result.IsBodyHtml);
        }

        [Fact]
        public void GenerateHeader_GivenMessageWasGenerated_ReturnsExpectedHeaderHtml()
        {
            // Arrange
            string confirmationCode = "123456";
            string expectedResult = "<header>" +
                                    " <h1>Kod za promjenu lozinke</h1>" +
                                    "</header>";

            var method = typeof(ResetPasswordEmailContentGenerator).GetMethod(
                               "GenerateHeader",
                               BindingFlags.NonPublic | BindingFlags.Instance
                             );
            var emailContentGenerator = new ResetPasswordEmailContentGenerator(confirmationCode);

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GenerateBody_GivenConfirmationCode_ReturnsExpectedBody()
        {
            // Arrange
            string confirmationCode = "123456";
            string expectedResult = $"Vaš kod je {confirmationCode}";

            var method = typeof(ResetPasswordEmailContentGenerator).GetMethod(
                               "GenerateBody",
                               BindingFlags.NonPublic | BindingFlags.Instance
                             );
            var emailContentGenerator = new ResetPasswordEmailContentGenerator(confirmationCode);

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GenerateFooter_GivenMessageWasGenerated_ReturnsExpectedFooter()
        {
            // Arrange
            string expectedResult = "<footer>" +
                                    "<br>" +
                                    "<b>Vaš Fusion.</b>" +
                                    "<br><br>" +
                                    "</footer>";

            var method = typeof(ResetPasswordEmailContentGenerator).GetMethod(
                               "GenerateFooter",
                               BindingFlags.NonPublic | BindingFlags.Instance
                             );
            var emailContentGenerator = new ResetPasswordEmailContentGenerator("123456");

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}
