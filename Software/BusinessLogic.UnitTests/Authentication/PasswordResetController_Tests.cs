using BusinessLogicLayer.Authentication;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication
{
    public class PasswordResetController_Tests
    {
        [Fact]
        public void SendResetCodeByEmail_MethodExists_NoExceptionThrown()
        {
            // Arrange
            string userEmail = "test@gmail.com";
            var passwordResetController = new PasswordResetController();

            // Act
            passwordResetController.SendResetCodeByEmail(userEmail);

            // Assert
            // Ako metoda ne baci iznimku, test je prošao
        }
    }
}
