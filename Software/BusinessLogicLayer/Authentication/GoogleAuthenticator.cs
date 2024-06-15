namespace BusinessLogicLayer.Authentication {
    public class GoogleAuthenticator {
        private readonly string Issuer;
        private readonly string AccountTitle;
        private readonly byte[] SecretKey;
        public GoogleAuthenticator(string issuer, string accTitle, byte[] secretKey) {
            Issuer = issuer;
            AccountTitle = accTitle;
            SecretKey = secretKey;
        }

        public string GenerateGoogleAuthenticatorUri() {
            string secretKeyInBase32 = ConvertSecretKeyToString();
            return $"otpauth://totp/{Issuer}:{AccountTitle}?secret={secretKeyInBase32}&issuer={Issuer}&algorithm=SHA1&digits=6&period=30";
        }

        private string ConvertSecretKeyToString() {
            var secretKeyInBase32 = Google.Authenticator.Base32Encoding.ToString(SecretKey);
            ;
            return secretKeyInBase32;
        }
    }
}