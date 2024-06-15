using BusinessLogicLayer.Two_factor_authentication;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Two_factor_authentication {
    public class SecretKeyGenerator_Tests {

        [Fact]
        public void GenerateSecretKey_GivenKeyLength_ReturnsKey() {
           //Arrange
            SecretKeyGenerator keyGenerator = new SecretKeyGenerator();
            int lengthOfKey = 20;
            byte[] secretKey;

            //Act
            secretKey = keyGenerator.GenerateSecretKey(lengthOfKey);

            //Assert
            Action[] actions =
{
                () => Assert.NotNull(secretKey),
                () => Assert.IsType<Byte[]>(secretKey)
            };
            Assert.Multiple(actions);
        }

    }
}
