using BusinessLogicLayer.Validation;
using Xunit;

namespace BusinessLogic.UnitTests.Validation
{
	public class RegexValidator_Tests
	{
		[Fact]
		public void ContainsSpecialCharacters_GivenEmptyString_ReturnsFalse()
		{
			// Arrange
			string text = "";

			//	Act
			bool result = RegexValidator.ContainsSpecialCharacters(text);

			// Assert
			Assert.False(result);
		}

		[Theory]
		[InlineData("SamoSlova")]
		[InlineData("12345")]
		[InlineData("Slova12345")]
		public void ContainsSpecialCharacters_GivenStringWithoutSpecialCharacters_ReturnsFalse(string text)
		{
			// Arrange

			//	Act
			bool result = RegexValidator.ContainsSpecialCharacters(text);

			// Assert
			Assert.False(result);
		}

		[Theory]
		[InlineData("-tekst-")]
		[InlineData("#po$ebniZn@kov&%")]
		[InlineData(".;tocke:,")]
		[InlineData("([{Zagrade}])")]
		[InlineData("abcčćddžđ")]
		[InlineData("!?*^/\\")]
		public void ContainsSpecialCharacters_GivenStringWithSpecialCharacters_ReturnsTrue(string text)
		{
			// Arrange

			//	Act
			bool result = RegexValidator.ContainsSpecialCharacters(text);

			// Assert
			Assert.True(result);
		}
	}
}
