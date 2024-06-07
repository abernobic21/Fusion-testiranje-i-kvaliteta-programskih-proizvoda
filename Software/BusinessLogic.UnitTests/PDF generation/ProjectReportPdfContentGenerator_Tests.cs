using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.ServiceInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System.Reflection;
using Xunit;

namespace BusinessLogic.UnitTests.PDF_generation
{
	public class ProjectReportPdfContentGenerator_Tests
	{
		[Fact]
		public void GenerateLabelValuePairString_GivenValidStrings_ReturnsExpectedString()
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

			string expectedResult = $"<span><b>{label}</b>{value}</span><br>";

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateLabelValuePairString_GivenEmptyLabel_ReturnsEmptyString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "";
			string value = "Vrijednost";
			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GenerateLabelValuePairString_GivenEmptyValue_ReturnsEmptyString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "Oznaka: ";
			string value = "";
			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GenerateLabelValuePairString_GivenNullValue_ReturnsEmptyString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = "Oznaka: ";
			string value = null;
			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GenerateLabelValuePairString_GivenNullLabel_ReturnsEmptyString()
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			string label = null;
			string value = "Vrijednost";
			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}



	}
}
