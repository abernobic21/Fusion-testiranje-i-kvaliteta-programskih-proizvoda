using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validation;
using EmailTest;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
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
            if(isUsernameAvailable && isEmailAvailable)
            {
                string code = new ConfirmCodeGenerator().GeneratedCode();
                ConfirmationCode = code;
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
            if(code == ConfirmationCode)
            {
                UserService userService = new UserService();
                user.RegistrationDate = DateTime.Now;
                user.Password = PasswordEncrypter.Encypt(user.Password, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
                user.OpenProfile = true;
                if (userService.AddUser(user) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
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
