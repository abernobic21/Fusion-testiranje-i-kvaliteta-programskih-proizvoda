using BusinessLogicLayer.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BusinessLogicLayer.Validation.PasswordStrengthChecker;
using Xunit;

namespace BusinessLogic.UnitTests.Validation
{
	public class PasswordStrengthChecker_Tests
	{
		[Fact]
		public void CheckStrength_GivenPasswordIsEmptyString_ReturnsVeryWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();

			// Act
			var result = passwordStrengthChecker.CheckStrength("");

			// Assert
			Assert.Equal(PasswordStrength.VeryWeak, result);
		}

		[Fact]
		public void CheckStrength_GivenPasswordHasLessThanEightCharacters_ReturnsVeryWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "P@ss246";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.VeryWeak, result);
		}

		[Fact]
		public void CheckStrength_GivenShortLowercasePassword_ReturnsVeryWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "asretvbt";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.VeryWeak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerLowerCasePassword_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptddsv";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongLowercasePassword_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptddsvtn";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

	}
}
