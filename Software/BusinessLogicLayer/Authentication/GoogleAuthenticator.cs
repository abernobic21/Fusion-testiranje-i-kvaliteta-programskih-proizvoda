using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}