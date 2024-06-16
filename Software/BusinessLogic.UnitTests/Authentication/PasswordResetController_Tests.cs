using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.ServiceInterfaces;
using EmailTest;
using EntitiesLayer;
using FakeItEasy;
using System.Net.Mail;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication
{
    public class PasswordResetController_Tests
    {
        private IUserService _fakeUserService;
        private EmailSender _fakeEmailSender;
        private PasswordResetController _passwordResetController;

        public PasswordResetController_Tests()
        {
            _fakeUserService = A.Fake<IUserService>();
            var emailContentGenerator = A.Fake<IEmailContentGenerator>();
            _fakeEmailSender = A.Fake<EmailSender>(x => x.WithArgumentsForConstructor(() => new EmailSender(emailContentGenerator)));
            _passwordResetController = new PasswordResetController(_fakeUserService, _fakeEmailSender);
        }

        [Fact]
        public void SendResetCodeByEmail_MethodExists_NoExceptionThrown()
        {
            // Arrange
            string userEmail = "test@gmail.com";

            // Act
            _passwordResetController.SendResetCodeByEmail(userEmail);

            // Assert
            // Ako metoda ne baci iznimku, test je prošao
        }

        [Fact]
        public void SendResetCodeByEmail_UserExists_CodeGeneratedAndEmailSent()
        {
            // Arrange
            string userEmail = "test@example.com";
            var user = new User { Email = userEmail };
            A.CallTo(() => _fakeUserService.GetUserByEmail(userEmail)).Returns(user);

            var emailContentGenerator = A.Fake<IEmailContentGenerator>();
            A.CallTo(() => emailContentGenerator.GenerateEmailContent()).Returns(new MailMessage());

            //Act
            _passwordResetController.SendResetCodeByEmail(userEmail);

            // Assert
            A.CallTo(() => _fakeEmailSender.SendEmail(userEmail)).MustHaveHappenedOnceExactly();
        }

        [Fact]
        public void SendResetCodeByEmail_UserDoesNotExist_ThrowsUserNotFoundException()
        {
            // Arrange
            string userEmail = "nonexistent@example.com";
            A.CallTo(() => _fakeUserService.GetUserByEmail(userEmail)).Returns(null);

            // Act & Assert
            Assert.Throws<EmailException>(() => _passwordResetController.SendResetCodeByEmail(userEmail));
        }
    }
}
