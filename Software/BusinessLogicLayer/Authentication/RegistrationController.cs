using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validation;
using BusinessLogicLayer.ValidationInterfaces;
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
		private IPasswordEncrypter _passwordEncrypter;
		private IUserDataValidator _userDataValidator;
		private string _confirmationCode;
		public RegistrationController(IPasswordEncrypter passwordEncrypter, IUserDataValidator userDataValidator)
		{
			_passwordEncrypter = passwordEncrypter;
			_userDataValidator = userDataValidator;
		}


		public bool BeginRegistration(User user) {

			bool isUsernameAvailable = _userDataValidator.CheckUsernameAvailability(user.Username);
			bool isEmailAvailable = _userDataValidator.CheckEmailAvailability(user.Email);

			if (isUsernameAvailable && isEmailAvailable) {
				_confirmationCode = ConfirmationCodeGenerator.GenerateCode();
				SendEmail(user.Email);
				return true;
			} else {
				return false;
			}
		}
		public bool FinishRegistration(string code, User user)
		{
			if (code == _confirmationCode)
			{
				user.RegistrationDate = DateTime.Now;
				user.Password = _passwordEncrypter.Encrypt(user.Password, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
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
			RegistrationEmailContentGenerator registrationEmailContentGenerator = new RegistrationEmailContentGenerator(_confirmationCode);
			EmailSender emailSender = new EmailSender(registrationEmailContentGenerator);
			emailSender.SendEmail(email);
		}


	}
}
