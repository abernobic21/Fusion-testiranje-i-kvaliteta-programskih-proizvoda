namespace BusinessLogicLayer.Authentication {
    public class GoogleAuthenticator {

        public string GenerateGoogleAuthenticatorUri(string issuer, string accTitle, byte[] secretKey) {
            string secretKeyInBase32 = ConvertSecretKeyToBase32(secretKey);
            return $"otpauth://totp/{issuer}:{accTitle}?secret={secretKeyInBase32}&issuer={issuer}&algorithm=SHA1&digits=6&period=30";
        }

        private string ConvertSecretKeyToBase32(byte[] secretKey) {
            return Google.Authenticator.Base32Encoding.ToString(secretKey);
        }
    }
}