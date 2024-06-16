using OtpNet;

namespace BusinessLogicLayer.Two_factor_authentication {
    public class SecretKeyGenerator {

        public byte[] GenerateSecretKey(int lengthOfKey) {
            byte[] secretKey;

            secretKey = KeyGeneration.GenerateRandomKey(20);

            return secretKey;
        }

    }
}
