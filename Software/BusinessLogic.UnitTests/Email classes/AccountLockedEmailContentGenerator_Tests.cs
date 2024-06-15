using BusinessLogicLayer.Email_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes {
    public class AccountLockedEmailContentGenerator_Tests {

        [Fact]
        public void AccountLockedEmailContentGenerator_GivenClassExists() {
            //Act
            AccountLockedEmailContentGenerator accountLockedEmailGenerator = new AccountLockedEmailContentGenerator();
        }

        [Fact]
        public void GenerateHeader_GivenMessageWasGenerated_ReturnsExpectedHeaderHtml() {
            // Arrange
            string expectedResult = "<header>" +
                                    " <h1> Vaš korisnički račun je blokiran </h1>" +
                                    "</header>";

            var method = typeof(AccountLockedEmailContentGenerator).GetMethod("GenerateHeader", BindingFlags.NonPublic | BindingFlags.Instance);

            var emailContentGenerator = new AccountLockedEmailContentGenerator();

            // Act
            var result = (string)method.Invoke(emailContentGenerator, null);

            // Assert
            Assert.Equal(expectedResult, result);
        }
    }
}
