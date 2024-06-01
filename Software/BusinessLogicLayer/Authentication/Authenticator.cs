using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer {
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public static class Authenticator
    {
        public static User LoggedInUser = null;

        public static bool AuthenticateUser(string usernameOrEmail, string password)
        {
            
            var userService = new UserService();
            List<User> users = userService.GetUsersByUsernameOrEmail(usernameOrEmail);
            if(users.Count==1)
            {   
                string encryptedPassword = EncryptPassword(password, users.First().RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
                if(users.First().Password != encryptedPassword)
                {
                    return false;
                }
                LoggedInUser = users.First();
                return true;
            }else
            {
                return false;
            }
        }

        private static string EncryptPassword(string password, string registrationDate)
        {
            IPasswordEncrypter passwordEncrypter = new Sha256PasswordEncrypter();
            return passwordEncrypter.Encrypt(password, registrationDate);
        }
    }
}
