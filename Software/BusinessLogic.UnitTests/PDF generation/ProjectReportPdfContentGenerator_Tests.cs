using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.ServiceInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Reflection;
using Xunit;

namespace BusinessLogic.UnitTests.PDF_generation
{
	public class ProjectReportPdfContentGenerator_Tests
	{

		[Fact]
		public void GenerateLabelValuePairString_GivenValidInput_ReturnsExpectedString()
		{
			// Arrange
			var generateLabelValuePairString = GetPrivateMethod("GenerateLabelValuePairString");

			string label = "Oznaka: ";
			string value = "Vrijednost";
			var parameters = new object[] { label, value };

			string expectedResult = "<span><b>Oznaka: </b>Vrijednost</span><br>";

			// Act
			string result = (string)generateLabelValuePairString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Theory]
		[InlineData("", "Vrijednost", "")]
		[InlineData("Oznaka: ", "", "")]
		[InlineData(null, "Vrijednost", "")]
		[InlineData("Oznaka: ", null, "")]
		public void GenerateLabelValuePairString_GivenInvalidInput_ReturnsEmptyString(string label, string value, string expectedResult)
		{
			// Arrange
			var generateLabelValuePairString = GetPrivateMethod("GenerateLabelValuePairString");

			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateDiffernceString_GivenDifferenceGreaterThanZero_ReturnsStringWithGreenTextClass()
		{
			// Arrange
			var generateDiffernceString = GetPrivateMethod("GenerateDiffernceString");

			decimal difference = 10;

			var parameters = new object[] { difference };

			string expectedResult = $"<b>Razlika: </b><span class=\"green-text\">{difference}</span><br>";

			// Act
			string result = (string)generateDiffernceString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateDiffernceString_GivenDifferenceSmallerThanZero_ReturnsStringWithRedTextClass()
		{
			// Arrange
			var generateDiffernceString = GetPrivateMethod("GenerateDiffernceString");

			decimal difference = -10;

			var parameters = new object[] { difference };

			string expectedResult = $"<b>Razlika: </b><span class=\"red-text\">{difference}</span><br>";

			// Act
			string result = (string)generateDiffernceString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateDiffernceString_GivenDifferenceEqualToZero_ReturnsStringWithoutTextClass()
		{
			// Arrange
			var generateDiffernceString = GetPrivateMethod("GenerateDiffernceString");

			decimal difference = 0;

			var parameters = new object[] { difference };

			string expectedResult = $"<b>Razlika: </b><span class=\"\">{difference}</span><br>";

			// Act
			string result = (string)generateDiffernceString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact] 
		public void GenerateTimeSpanInDaysString_GivenValidInput_ReturnsExpectedString()
		{
			// Arrange
			var generateTimeSpanInDaysString = GetPrivateMethod("GenerateTimeSpanInDaysString");

			string label = "Trajanje: ";
			TimeSpan? duration = new TimeSpan(10,0,0,0);
			var parameters = new object[] { label, duration };

			string expectedResult = $"<span><b>{label}</b>10 dana</span><br>";

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}


		[Theory]
		[InlineData("0")]
		[InlineData("-10")]
		public void GenerateTimeSpanInDaysString_GivenDurationNotGreaterThanZero_ReturnsEmptyString( string durationString)
		{
			// Arrange
			var generateTimeSpanInDaysString = GetPrivateMethod("GenerateTimeSpanInDaysString");

			string label = "Trajanje: ";
			TimeSpan? duration = TimeSpan.Parse(durationString);
			var parameters = new object[] { label, duration };

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal("", result);
		}


		[Fact]
		public void GenerateTimeSpanInDaysString_GivenNullDuration_ReturnsEmptyString()
		{
			// Arrange
			var generateTimeSpanInDaysString = GetPrivateMethod("GenerateTimeSpanInDaysString");

			string label = "Trajanje: ";
			TimeSpan? duration = null;
			var parameters = new object[] { label, duration };

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal("", result);
		}


		[Fact]
		public void GenerateTimeSpanInDaysString_GivenNullLabel_ReturnsEmptyString()
		{
			// Arrange
			var generateTimeSpanInDaysString = GetPrivateMethod("GenerateTimeSpanInDaysString");

			string label = null;
			TimeSpan? duration = new TimeSpan(10, 0, 0, 0);
			var parameters = new object[] { label, duration };

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void FormatDate_GivenValidDate_ReturnsToShortDateString()
		{
			// Arrange
			var formatDate = GetPrivateMethod("FormatDate");

			DateTime date = new DateTime(2000, 1, 1);
			var parameters = new object[] { date };

			string expectedResult = date.ToShortDateString();

			// Act
			string result = (string)formatDate.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}


		[Fact]
		public void FormatDate_GivenNullDate_ReturnsEmptyString()
		{
			// Arrange
			var formatDate = GetPrivateMethod("FormatDate");

			DateTime? date = null;
			var parameters = new object[] { date };

			// Act
			string result = (string)formatDate.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GetTimeSpanString_GivenValidTimeSpan_ReturnsExpectedString()
		{
			// Arrange
			var getTimeSpanString = GetPrivateMethod("GetTimeSpanString");

			TimeSpan duration = new TimeSpan(10,10,10,10);
			var parameters = new object[] { duration };

			string expectedResult = "10 dana, 10h, 10min, 10s";

			// Act
			string result = (string)getTimeSpanString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}


		private 
			ProjectReportPdfContentGenerator CreateBasicProjectReportPdfContentGenerator()
		{
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			return new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);
		}

		private MethodInfo GetPrivateMethod(string methodName)
		{
			var projectReportPdfContentGenerator = CreateBasicProjectReportPdfContentGenerator();
			return projectReportPdfContentGenerator.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance);
		}

	}
}
