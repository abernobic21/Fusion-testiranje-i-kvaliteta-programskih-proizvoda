namespace BusinessLogicLayer.Authentication {
    public interface IGoogleAuthenticator {
        string GenerateGoogleAuthenticatorUri(string issuer, string accTitle, byte[] secretKey);
        bool VerifyTotp(byte[] secretKey, string totp);
    }
}