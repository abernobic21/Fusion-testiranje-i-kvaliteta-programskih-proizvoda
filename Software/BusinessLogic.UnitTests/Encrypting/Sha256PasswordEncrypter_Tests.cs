using BusinessLogicLayer.Encrypting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Encrypting {
    public class Sha256PasswordEncrypter_Tests {
        [Theory]
        [InlineData("password", "", "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8")]
        [InlineData("password", "salt", "7a37b85c8918eac19a9089c0fa5a2ab4dce3f90528dcdeec108b23ddf3607b99")]
        public void Encrypt_ValidPasswordAndSalt_ReturnsExpectedHash(string password, string salt, string expectedHash) {
            // Arrange
            var encrypter = new Sha256PasswordEncrypter();

            // Act
            var result = encrypter.Encrypt(password, salt);

            // Assert
            Assert.Equal(expectedHash, result);
        }
    }
}
