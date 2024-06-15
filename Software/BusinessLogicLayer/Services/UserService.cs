using BusinessLogicLayer.ServiceInterfaces;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{
	public class UserService : IUserService
	{
		private IUserRepository _userRepository;

		public UserService(IUserRepository userRepository)
		{
			_userRepository = userRepository;
		}

		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		public List<User> GetUsersByUsernameOrEmail(string usernameOrEmail)
		{
			return _userRepository.GetUserByNameOrEmail(usernameOrEmail).ToList();
		}

		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public User GetUserByUsername(string username)
		{
			return _userRepository.GetUserByUsername(username).AsEnumerable().FirstOrDefault();
		}

		public User GetUserByEmail(string email)
		{
			return _userRepository.GetUserByEmail(email).AsEnumerable().FirstOrDefault();
		}

		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		public int AddUser(User user)
		{
			return _userRepository.Add(user);
		}

		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public bool UpdateUser(User user)
		{
			bool isSuccessful;

			int affectedRows = _userRepository.Update(user);
			isSuccessful = affectedRows > 0;

			return isSuccessful;
		}

        public int SetUsersSecretKeyByUserId(int userId, byte[] secretKey) 
		{
            return _userRepository.SetUsersSecretKeyByUserId(userId, secretKey);
        }

        public byte[] GetUserSecretKeyByUserId(int userId)
		{
            return _userRepository.GetUserSecretKeyByUserId(userId).FirstOrDefault();
        }
    }
}
