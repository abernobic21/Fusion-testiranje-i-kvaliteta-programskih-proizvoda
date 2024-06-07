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
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project,taskService,teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "Oznaka: ";
			string value = "Vrijednost";
			var parameters = new object[] { label, value };

			string expectedResult = "<span><b>Oznaka: </b>Vrijednost</span><br>";

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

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
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateDiffernceString_GivenDifferenceGreaterThanZero_ReturnsStringWithGreenTextClass()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateDiffernceString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateDiffernceString", BindingFlags.NonPublic | BindingFlags.Instance);

			decimal difference = 10;

			var parameters = new object[] { difference };

			string expectedResult = $"<b>Razlika: </b><span class=\"green-text\">{difference}</span><br>";

			// Act
			string result = (string)generateDiffernceString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateDiffernceString_GivenDifferenceSmallerThanZero_ReturnsStringWithRedTextClass()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateDiffernceString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateDiffernceString", BindingFlags.NonPublic | BindingFlags.Instance);

			decimal difference = -10;

			var parameters = new object[] { difference };

			string expectedResult = $"<b>Razlika: </b><span class=\"red-text\">{difference}</span><br>";

			// Act
			string result = (string)generateDiffernceString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateDiffernceString_GivenDifferenceEqualToZero_ReturnsStringWithoutTextClass()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateDiffernceString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateDiffernceString", BindingFlags.NonPublic | BindingFlags.Instance);

			decimal difference = 0;

			var parameters = new object[] { difference };

			string expectedResult = $"<b>Razlika: </b><span class=\"\">{difference}</span><br>";

			// Act
			string result = (string)generateDiffernceString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact] 
		public void GenerateTimeSpanInDaysString_GivenValidInput_ReturnsExpectedString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateTimeSpanInDaysString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateTimeSpanInDaysString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "Trajanje: ";
			TimeSpan? duration = new TimeSpan(10,0,0,0);
			var parameters = new object[] { label, duration };

			string expectedResult = $"<span><b>{label}</b>10 dana</span><br>";

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}


		[Theory]
		[InlineData("0")]
		[InlineData("-10")]
		public void GenerateTimeSpanInDaysString_GivenDurationNotGreaterThanZero_ReturnsEmptyString( string durationString)
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateTimeSpanInDaysString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateTimeSpanInDaysString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "Trajanje: ";
			TimeSpan? duration = TimeSpan.Parse(durationString);
			var parameters = new object[] { label, duration };

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}


		[Fact]
		public void GenerateTimeSpanInDaysString_GivenNullDuration_ReturnsEmptyString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateTimeSpanInDaysString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateTimeSpanInDaysString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "Trajanje: ";
			TimeSpan? duration = null;
			var parameters = new object[] { label, duration };

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}


		[Fact]
		public void GenerateTimeSpanInDaysString_GivenNullLabel_ReturnsEmptyString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateTimeSpanInDaysString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateTimeSpanInDaysString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = null;
			TimeSpan? duration = new TimeSpan(10, 0, 0, 0);
			var parameters = new object[] { label, duration };

			// Act
			string result = (string)generateTimeSpanInDaysString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}


	}
}
