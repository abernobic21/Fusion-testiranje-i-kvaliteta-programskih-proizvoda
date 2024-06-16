using BusinessLogicLayer.Two_factor_authentication;
using System;
using Xunit;

namespace BusinessLogic.UnitTests.Two_factor_authentication {
    public class SecretKeyGenerator_Tests {

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(20)]
        public void GenerateSecretKey_GivenKeyLength_ReturnsKey(int lengthOfKey) {
           //Arrange
            SecretKeyGenerator keyGenerator = new SecretKeyGenerator();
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
