using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;

namespace BusinessLogicLayer.Validation
{
    public class UserDataValidator
    {
        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public bool CheckUsernameAvailability(string username)
        {
            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                var user = userService.GetUserByUsername(username);
                return user == null;
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public bool CheckEmailAvailability(string email)
        {
            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                var user = userService.GetUserByEmail(email);
                return user == null;
            }
        }

        public bool IsPasswordEqualToCurrent(IPasswordEncrypter passwordEncrypter, string newPassword, User user)
        {
            string newPasswordEncrypted = passwordEncrypter.Encrypt(newPassword, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
            return newPasswordEncrypted == user.Password;
        }


    }
}
