namespace BusinessLogicLayer.Encrypting {
    public interface IPasswordEncrypter {
        string Encrypt(string password, string salt);
    }
}
