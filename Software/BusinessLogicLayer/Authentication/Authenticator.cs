using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EmailTest;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer
{

    public enum AuthenticatorResult {
        Success,
        WrongData,
        AccountLocked
    }
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public static class Authenticator
    {
        public static User LoggedInUser = null;

        public static AuthenticatorResult AuthenticateUser(string usernameOrEmail, string password, IUserService userService)
        {
            using (var userRepository = new UserRepository())
            {
                List<User> users = userService.GetUsersByUsernameOrEmail(usernameOrEmail);

                if (users.Count != 1)
                {
                    return AuthenticatorResult.WrongData;
                }

                User user = users.First();

                if(user.FailedLoginAttempts >= 3) 
                    return AuthenticatorResult.AccountLocked;
                

                if (!IsPasswordValid(user, password))
                {
                    user.FailedLoginAttempts++;
                    userService.UpdateUser(user);

                    if(user.FailedLoginAttempts == 3)
                        SendAccountLockedEmail(user.Email);

                    return AuthenticatorResult.WrongData;
                }
                SetLoggedInUser(user);

                user.FailedLoginAttempts = 0;
                userService.UpdateUser(user);

                return AuthenticatorResult.Success;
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

        private static void SendAccountLockedEmail(string email) {
            AccountLockedEmailContentGenerator accountLockedEmailContentGenerator = new AccountLockedEmailContentGenerator();
            EmailSender emailSender = new EmailSender(accountLockedEmailContentGenerator);
            emailSender.SendEmail(email);
        }
    }
}
