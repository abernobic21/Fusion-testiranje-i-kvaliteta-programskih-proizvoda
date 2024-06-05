using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using EntitiesLayer;

namespace BusinessLogicLayer.Validation
{
	public class UserDataValidator
	{
		private readonly UserService userService = new UserService();
		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public bool CheckUsernameAvailability(string username)
		{
			var user = userService.GetUserByUsername(username);
			return user == null;
		}

		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		public bool CheckEmailAvailability(string email)
		{
			var user = userService.GetUserByEmail(email);
			return user == null;
		}

		public bool IsPasswordEqualToCurrent(IPasswordEncrypter passwordEncrypter, string newPassword, User user)
		{
			string newPasswordEncrypted = passwordEncrypter.Encrypt(newPassword, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
			return newPasswordEncrypted == user.Password;
		}


	}
}
