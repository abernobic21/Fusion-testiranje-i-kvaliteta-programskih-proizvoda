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
		[Theory]
		[InlineData("Oznaka: ", "Vrijednost", "<span><b>Oznaka: </b>Vrijednost</span><br>")]
		[InlineData("", "Vrijednost", "")]
		[InlineData("Oznaka: ", "", "")]
		[InlineData(null, "Vrijednost", "")]
		[InlineData("Oznaka: ", null, "")]
		public void GenerateLabelValuePairString_GivenValidStrings_ReturnsExpectedString(string label, string value, string expectedResult)
		{
			// Arrange
			var project = new Project();
			var taskService = A.Fake<ITaskService>();
			var teamMemberService = A.Fake<ITeamMemberService>();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project,taskService,teamMemberService);

			var generateLabelValuePairString = projectReportPdfContentGenerator.GetType().GetMethod("GenerateLabelValuePairString", BindingFlags.NonPublic | BindingFlags.Instance);

			var parameters = new object[] { label, value };

			// Act
			string result = (string)generateLabelValuePairString.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}




	}
}
