using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validation;
using DataAccessLayer.EntitiyRepositories;
using EmailTest;
using EntitiesLayer;
using System;

namespace BusinessLogicLayer.Authentication
{
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public class RegistrationController
    {
        private IPasswordEncrypter PasswordEncrypter;
        private string ConfirmationCode;
        public RegistrationController(IPasswordEncrypter passwordEncrypter)
        {
            PasswordEncrypter = passwordEncrypter;
        }


        public bool BeginRegistration(User user)
        {
            UserDataValidator userDataValidator = new UserDataValidator();
            bool isUsernameAvailable = userDataValidator.CheckUsernameAvailability(user.Username);
            bool isEmailAvailable = userDataValidator.CheckEmailAvailability(user.Email);
            if (isUsernameAvailable && isEmailAvailable)
            {
                ConfirmationCode = ConfirmationCodeGenerator.GeneratedCode();
                SendEmail(user.Email);
                return true;

            }
            else
            {
                return false;
            }

        }

        public bool FinishRegistration(string code, User user)
        {
            if (code == ConfirmationCode)
            {
                user.RegistrationDate = DateTime.Now;
                user.Password = PasswordEncrypter.Encrypt(user.Password, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
                user.OpenProfile = true;
                using (var userRepository = new UserRepository())
                {
                    UserService userService = new UserService(userRepository);
                    if (userService.AddUser(user) == 1)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }

        }

        private void SendEmail(string email)
        {
            RegistrationEmailContentGenerator registrationEmailContentGenerator = new RegistrationEmailContentGenerator(ConfirmationCode);
            EmailSender emailSender = new EmailSender(registrationEmailContentGenerator);
            emailSender.SendEmail(email);
        }


    }
}
