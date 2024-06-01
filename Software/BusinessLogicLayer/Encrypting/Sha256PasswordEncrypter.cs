using System.Security.Cryptography;
using System.Text;

namespace BusinessLogicLayer.Encrypting {
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public class Sha256PasswordEncrypter : IPasswordEncrypter {
        public string Encrypt(string password, string salt) {
            byte[] hashBytes = ComputeHash(password, salt);

            return ConvertBytesToHexString(hashBytes);

        }

        private byte[] ComputeHash(string password, string salt) {

            using (SHA256 sha256Hash = SHA256.Create()) {

                return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
            }
        }

        private string ConvertBytesToHexString(byte[] bytes) {

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < bytes.Length; i++) {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
