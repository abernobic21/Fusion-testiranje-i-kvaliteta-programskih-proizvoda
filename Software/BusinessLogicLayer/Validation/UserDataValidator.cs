using BusinessLogicLayer.Services;

namespace BusinessLogicLayer.Validation
{
	public class UserDataValidator
	{
		private readonly UserService userService;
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

	}
}
