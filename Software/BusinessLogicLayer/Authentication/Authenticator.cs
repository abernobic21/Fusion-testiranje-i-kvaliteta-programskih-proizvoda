using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer
{
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public static class Authenticator
    {
        public static User LoggedInUser = null;

        public static bool AuthenticateUser(string usernameOrEmail, string password)
        {
            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                List<User> users = userService.GetUsersByUsernameOrEmail(usernameOrEmail);

                if (users.Count != 1)
                {
                    return false;
                }

                User user = users.First();
                if (!IsPasswordValid(user, password))
                {
                    return false;
                }
                SetLoggedInUser(user);
                return true;
            }
        }

        public static void LogOut()
        {
            LoggedInUser = null;

		}
        private static bool IsPasswordValid(User user, string password)
        {
            string encryptedPassword = EncryptPassword(password, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
            return user.Password == encryptedPassword;
        }

        private static void SetLoggedInUser(User user)
        {
            LoggedInUser = user;
        }

        private static string EncryptPassword(string password, string registrationDate)
        {
            IPasswordEncrypter passwordEncrypter = new Sha256PasswordEncrypter();
            return passwordEncrypter.Encrypt(password, registrationDate);
        }
    }
}
