using BusinessLogicLayer.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication {
    public class ConfirmationCodeGenerator_Tests {
        
        [Fact]
        public void GenerateCode_GivenGeneratedCodeHasToBeSixCharactersLong_ReturnsCodeWithSixCharacters() {
            // Arrange
            string code;

            // Act
            code = ConfirmationCodeGenerator.GenerateCode();

            // Assert
            Assert.Equal(6, code.Length);
        }

        [Fact]
        public void GenerateCode_GivenGeneratedCodeCanHaveCapitelLettersAndNumbers_ReturnsCodeWithCapitelLettersAndNubers() {
            // Arrange
            string expectedCharacters = "ABCDEFGHIJKLMNOPRQSTUVZYX0123456789";
            string code;

            // Act
            code = ConfirmationCodeGenerator.GenerateCode();

            // Assert
            Action[] actions = {
                () => Assert.Contains(code[0], expectedCharacters),
                () => Assert.Contains(code[1], expectedCharacters),
                () => Assert.Contains(code[2], expectedCharacters),
                () => Assert.Contains(code[3], expectedCharacters),
                () => Assert.Contains(code[4], expectedCharacters),
                () => Assert.Contains(code[5], expectedCharacters)
            };

            Assert.Multiple(actions);
        }

    }
}
