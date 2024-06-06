using EntitiesLayer;
using System.Collections.Generic;

namespace BusinessLogicLayer.ServiceInterfaces
{
	public interface IUserService
	{
		int AddUser(User user);
		User GetUserByEmail(string email);
		User GetUserByUsername(string username);
		List<User> GetUsersByUsernameOrEmail(string usernameOrEmail);
		bool UpdateUser(User user);
	}
}