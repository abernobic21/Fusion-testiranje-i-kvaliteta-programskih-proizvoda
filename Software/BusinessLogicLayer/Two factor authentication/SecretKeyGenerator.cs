using OtpNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Two_factor_authentication {
    public class SecretKeyGenerator {

        public byte[] GenerateSecretKey(int lengthOfKey) {
            byte[] secretKey;

            secretKey = KeyGeneration.GenerateRandomKey(20);

            return secretKey;
        }

    }
}
