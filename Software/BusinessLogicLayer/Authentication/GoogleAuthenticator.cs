using Google.Authenticator;
using System.Net.Sockets;

namespace BusinessLogicLayer.Authentication {
    public class GoogleAuthenticator : IGoogleAuthenticator {

        public string GenerateGoogleAuthenticatorUri(string issuer, string accTitle, byte[] secretKey) {
            string secretKeyInBase32 = ConvertSecretKeyToBase32(secretKey);
            return $"otpauth://totp/{issuer}:{accTitle}?secret={secretKeyInBase32}&issuer={issuer}&algorithm=SHA1&digits=6&period=30";
        }

        public bool VerifyTotp(byte[] secretKey, string totp) {
            TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            bool result = tfa.ValidateTwoFactorPIN(secretKey, totp);
            return result;
        }

        private string ConvertSecretKeyToBase32(byte[] secretKey) {
            return Base32Encoding.ToString(secretKey);
        }
    }
}