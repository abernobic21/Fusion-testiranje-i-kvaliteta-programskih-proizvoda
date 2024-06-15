using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.ServiceInterfaces;
using EmailTest;

namespace BusinessLogicLayer.Authentication
{
    public class PasswordResetController
    {
        private readonly IUserService _userService;
        private readonly EmailSender _emailSender;

        public PasswordResetController(IUserService userService, EmailSender emailSender)
        {
            _userService = userService;
            _emailSender = emailSender;
        }

        public void SendResetCodeByEmail(string email)
        {
            var user = _userService.GetUserByEmail(email);

            if (user != null)
            {
                var resetCode = ConfirmationCodeGenerator.GenerateCode();

                _emailSender.SendEmail(user.Email);
            }
            else
            {
                throw new EmailException("Korisnik s unesenom email adresom ne postoji!");
            }
        }
    }
}
