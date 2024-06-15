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

		[Fact]
		public void CheckStrength_GivenShortPasswordWithUppercaseCharacter_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "asreDvbt";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithUppercaseCharacter_ReturnsModerate()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptdDsv";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Moderate, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithUppercaseCharacter_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptdDsvtn";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenShortPasswordWithNumber_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "asre2vbt";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithNumber_ReturnsModerate()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptd2sv";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Moderate, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithNumber_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptd2svtn";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenShortPasswordWithNumberAndUppercaseLetter_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "asreDvb2";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithNumberAndUppercaseLetter_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptdDs2";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithNumberAndUppercaseLetter_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptdDsvt2";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}
		[Fact]
		public void CheckStrength_GivenShortPasswordWithSpecialCharacter_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "asre@vbt";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordSpecialCharacter_ReturnsModerate()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptd@sv";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Moderate, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithSpecialCharacter_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvsaptd@svtn";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithNumberAndUppercaseLetterAndSpecialCharacter_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvs@ptdDs2";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithNumberAndUppercaseLetterAndSpecialCharacter_ReturnsStrong()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rvs@ptdDsvt2";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenModeratePasswordWithRepeatedCharacters_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "rs@@@dD2";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenModeratePasswordWithSequentialCharacters_ReturnsWeak()
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();
			string password = "s@pDs123";

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Theory]
		[InlineData("1admin@B")]
		[InlineData("bpassword@")]
		[InlineData("Ap@sswords")]
		[InlineData("@qwertyS1")]
		public void CheckStrength_GivenStrongPasswordWithCommonPattern_ReturnsWeak(string password)
		{
			// Arrange
			var passwordStrengthChecker = new PasswordStrengthChecker();

			// Act
			var result = passwordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}


	}
}
