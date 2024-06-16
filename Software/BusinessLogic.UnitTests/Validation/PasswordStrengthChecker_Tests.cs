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
			// Act
			var result = PasswordStrengthChecker.CheckStrength("");

			// Assert
			Assert.Equal(PasswordStrength.VeryWeak, result);
		}

		[Fact]
		public void CheckStrength_GivenPasswordHasLessThanEightCharacters_ReturnsVeryWeak()
		{
			// Arrange
			string password = "P@ss246";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.VeryWeak, result);
		}

		[Fact]
		public void CheckStrength_GivenShortLowercasePassword_ReturnsVeryWeak()
		{
			// Arrange
			string password = "asretvbt";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.VeryWeak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerLowerCasePassword_ReturnsWeak()
		{
			// Arrange
			string password = "rvsaptddsv";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongLowercasePassword_ReturnsStrong()
		{
			// Arrange
			string password = "rvsaptddsvtn";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenShortPasswordWithUppercaseCharacter_ReturnsWeak()
		{
			// Arrange
			string password = "asreDvbt";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithUppercaseCharacter_ReturnsModerate()
		{
			// Arrange
			string password = "rvsaptdDsv";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Moderate, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithUppercaseCharacter_ReturnsStrong()
		{
			// Arrange
			string password = "rvsaptdDsvtn";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenShortPasswordWithNumber_ReturnsWeak()
		{
			// Arrange
			string password = "asre2vbt";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithNumber_ReturnsModerate()
		{
			// Arrange
			string password = "rvsaptd2sv";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Moderate, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithNumber_ReturnsStrong()
		{
			// Arrange
			string password = "rvsaptd2svtn";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenShortPasswordWithNumberAndUppercaseLetter_ReturnsWeak()
		{
			// Arrange
			string password = "asreDvb2";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithNumberAndUppercaseLetter_ReturnsStrong()
		{
			// Arrange
			string password = "rvsaptdDs2";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithNumberAndUppercaseLetter_ReturnsStrong()
		{
			// Arrange
			string password = "rvsaptdDsvt2";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}
		[Fact]
		public void CheckStrength_GivenShortPasswordWithSpecialCharacter_ReturnsWeak()
		{
			// Arrange
			string password = "asre@vbt";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordSpecialCharacter_ReturnsModerate()
		{
			// Arrange
			string password = "rvsaptd@sv";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Moderate, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithSpecialCharacter_ReturnsStrong()
		{
			// Arrange
			string password = "rvsaptd@svtn";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenLongerPasswordWithNumberAndUppercaseLetterAndSpecialCharacter_ReturnsStrong()
		{
			// Arrange
			string password = "rvs@ptdDs2";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenVeryLongPasswordWithNumberAndUppercaseLetterAndSpecialCharacter_ReturnsStrong()
		{
			// Arrange
			string password = "rvs@ptdDsvt2";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Strong, result);
		}

		[Fact]
		public void CheckStrength_GivenModeratePasswordWithRepeatedCharacters_ReturnsWeak()
		{
			// Arrange
			string password = "rs@@@dD2";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}

		[Fact]
		public void CheckStrength_GivenModeratePasswordWithSequentialCharacters_ReturnsWeak()
		{
			// Arrange
			string password = "s@pDs123";

			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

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
			// Act
			var result = PasswordStrengthChecker.CheckStrength(password);

			// Assert
			Assert.Equal(PasswordStrength.Weak, result);
		}


	}
}
