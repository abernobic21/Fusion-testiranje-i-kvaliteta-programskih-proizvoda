using BusinessLogicLayer.Encrypting;
using EntitiesLayer;

namespace BusinessLogicLayer.ValidationInterfaces {
    public interface IUserDataValidator {
        bool CheckEmailAvailability(string email);
        bool CheckIsPasswordEqualToCurrent(IPasswordEncrypter passwordEncrypter, string newPassword, User user);
        bool CheckUsernameAvailability(string username);
    }
}