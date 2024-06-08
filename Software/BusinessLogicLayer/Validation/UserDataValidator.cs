using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.ValidationInterfaces;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;

namespace BusinessLogicLayer.Validation {
    public class UserDataValidator : IUserDataValidator {

        private IUserService _userService;

        public UserDataValidator(IUserService userService) {
            _userService = userService;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public bool CheckUsernameAvailability(string username) {
            var user = _userService.GetUserByUsername(username);
            return user == null;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public bool CheckEmailAvailability(string email) {
            var user = _userService.GetUserByEmail(email);
            return user == null;
        }

        public bool CheckIsPasswordEqualToCurrent(IPasswordEncrypter passwordEncrypter, string newPassword, User user) {
            string newPasswordEncrypted = passwordEncrypter.Encrypt(newPassword, user.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
            return newPasswordEncrypted == user.Password;
        }


    }
}
