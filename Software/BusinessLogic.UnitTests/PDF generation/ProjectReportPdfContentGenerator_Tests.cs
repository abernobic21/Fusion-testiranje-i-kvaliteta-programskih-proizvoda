using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.ServiceInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Xunit;

namespace BusinessLogic.UnitTests.PDF_generation
{
	public class ProjectReportPdfContentGenerator_Tests
	{
        public ProjectReportPdfContentGenerator_Tests() {
            CultureInfo.CurrentCulture = new CultureInfo("hr-HR");
        }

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
			TimeSpan? duration = new TimeSpan(10, 0, 0, 0);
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
		public void GenerateTimeSpanInDaysString_GivenDurationNotGreaterThanZero_ReturnsEmptyString(string durationString)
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

			TimeSpan duration = new TimeSpan(10, 10, 10, 10);
			var parameters = new object[] { duration };

			string expectedResult = "10 dana, 10h, 10min, 10s";

			// Act
			string result = (string)getTimeSpanString.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		public void GenerateProjectInfo_SelectedProjectHasAllAttributes_ReturnsStringDescribingEveryAttribute()
		{
			// Arrange
			var project = CreateTestProject();
			project.FinishDate = new DateTime(2024, 1, 15);

			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTaskExpensesSumByProjectId(project.Id)).Returns(300);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, A.Fake<ITeamMemberService>());

			var generateProjectInfo = GetPrivateMethod("GenerateProjectInfo");
			var parameters = new object[] { };

			// Act
			string result = (string)generateProjectInfo.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Action[] actions =
			{
				() => Assert.Contains(GetLabelValuePairString("Naziv projekta: ","Test"),result),
				() => Assert.Contains(GetLabelValuePairString("Opis projekta: ","test"),result),
				() => Assert.Contains(GetLabelValuePairString("Datum početka: ","1.1.2024."),result),
				() => Assert.Contains(GetLabelValuePairString("Datum završetka: ","15.1.2024."),result),
				() => Assert.Contains(GetLabelValuePairString("Rok: ","10.1.2024."),result),
				() => Assert.Contains(GetLabelValuePairString("Projekt je trajao: ","14 dana"),result),
				() => Assert.Contains(GetLabelValuePairString("Projekt je kasnio: ","5 dana"),result),
				() => Assert.Contains(GetLabelValuePairString("Budžet: ","1000"),result),
				() => Assert.Contains(GetLabelValuePairString("Troškovi: ","300"),result),
				() => Assert.Contains("<b>Razlika: </b><span class=\"green-text\">700</span><br>",result),
			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateProjectInfo_SelectedProjectIsNotFinished_ReturnsStringWithoutDescribingDelayAndFinishTime()
		{
			// Arrange
			var project = CreateTestProject();
			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTaskExpensesSumByProjectId(project.Id)).Returns(300);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, A.Fake<ITeamMemberService>());

			var generateProjectInfo = GetPrivateMethod("GenerateProjectInfo");
			var parameters = new object[] { };

			// Act
			string result = (string)generateProjectInfo.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Action[] actions =
			{
				() => Assert.DoesNotContain("Datum završetka:",result),
				() => Assert.DoesNotContain("Projekt je trajao:",result),
				() => Assert.DoesNotContain("Projekt je kasnio:",result)

			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateProjectInfo_SelectedProjectHasMoreExpensesThanBudget_ReturnsStringContainingRedDifference()
		{
			// Arrange
			var project = CreateTestProject();
			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTaskExpensesSumByProjectId(project.Id)).Returns(2000);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, A.Fake<ITeamMemberService>());

			var generateProjectInfo = GetPrivateMethod("GenerateProjectInfo");
			var parameters = new object[] { };

			// Act
			string result = (string)generateProjectInfo.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Contains("<b>Razlika: </b><span class=\"red-text\">", result);
		}

		[Fact]
		public void GenerateProjectInfo_SelectedProjectHasSameBudgetAndExpenses_ReturnsStringContainingPlainDifference()
		{
			// Arrange
			var project = CreateTestProject();
			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTaskExpensesSumByProjectId(project.Id)).Returns(1000);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, A.Fake<ITeamMemberService>());

			var generateProjectInfo = GetPrivateMethod("GenerateProjectInfo");
			var parameters = new object[] { };

			// Act
			string result = (string)generateProjectInfo.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Contains("<b>Razlika: </b><span class=\"\">", result);
		}

		[Fact]
		public void GenerateProjectInfo_SelectedProjectHasMoreBudgetThanExpenses_ReturnsStringContainingGreenDifference()
		{
			// Arrange
			var project = CreateTestProject();
			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTaskExpensesSumByProjectId(project.Id)).Returns(500);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, taskService, A.Fake<ITeamMemberService>());

			var generateProjectInfo = GetPrivateMethod("GenerateProjectInfo");
			var parameters = new object[] { };

			// Act
			string result = (string)generateProjectInfo.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Contains("<b>Razlika: </b><span class=\"green-text\">", result);
		}

		[Fact]
		public void GenerateTeamMembersTable_SelectedProjectHasTeamMember_ReturnsStringTableWithTeamMembers()
		{
			// Arrange
			var projectId = 1; 
			var teamMembers = new List<TeamMember>
			{
				new TeamMember { User = new User { Username = "Test1" }, ProjectRole = new ProjectRole { Name = "Voditelj" } },
				new TeamMember { User = new User { Username = "Test2" }, ProjectRole = new ProjectRole { Name = "Član" } }

			};

			var teamMemberService = A.Fake<ITeamMemberService>();
			A.CallTo(() => teamMemberService.GetTeamMembersByProjectId(projectId)).Returns(teamMembers);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(new Project{Id=projectId}, A.Fake<ITaskService>(), teamMemberService);

			var generateTeamMembersTable = GetPrivateMethod("GenerateTeamMembersTable");
			var parameters = new object[] { };

			// Act
			string result = (string)generateTeamMembersTable.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Action[] actions =
{
				() => Assert.Contains("<table",result),
				() => Assert.Contains("</table>",result),
				() => Assert.Contains("<td> Test1 </td>",result),
				() => Assert.Contains("<td> Voditelj </td>",result),
				() => Assert.Contains("<td> Test2 </td>",result),
				() => Assert.Contains("<td> Član </td>",result),
			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateTeamMembersTable_SelectedProjectHasNoTeamMember_ReturnsEmptyString()
		{
			// Arrange
			var projectId = 1;
			var teamMembers = new List<TeamMember>();

			var teamMemberService = A.Fake<ITeamMemberService>();
			A.CallTo(() => teamMemberService.GetTeamMembersByProjectId(projectId)).Returns(teamMembers);
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(new Project { Id = projectId }, A.Fake<ITaskService>(), teamMemberService);

			var generateTeamMembersTable = GetPrivateMethod("GenerateTeamMembersTable");
			var parameters = new object[] { };

			// Act
			string result = (string)generateTeamMembersTable.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GenerateTaskDetails_GivenTaskHasOnlyNeccesaryData_ReturnsStringDescribingTask()
		{
			// Arrange
			var task = CreateTestTask();

			var generateTaskDetails = GetPrivateMethod("GenerateTaskDetails");
			var parameters = new object[] { task};

			// Act
			string result = (string)generateTaskDetails.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Action[] actions =
			{
				() => Assert.Contains(GetLabelValuePairString("Naziv: ","Test"),result),
				() => Assert.Contains(GetLabelValuePairString("Opis: ","test"),result),
				() => Assert.Contains(GetLabelValuePairString("Prioritet: ","Visoki"),result),
				() => Assert.Contains(GetLabelValuePairString("Status: ","U tijeku"),result),
				() => Assert.Contains(GetLabelValuePairString("Rok: ","1.1.2024. 0:00:00"),result),
			};
			Assert.Multiple(actions);
		}
		[Fact]
		public void GenerateTaskDetails_GivenTaskHasStartTime_ReturnsStringContainingStartTime()
		{
			// Arrange
			var task = CreateTestTask();
			task.StartTime = new DateTime(2024, 1, 1);

			var generateTaskDetails = GetPrivateMethod("GenerateTaskDetails");
			var parameters = new object[] { task };

			// Act
			string result = (string)generateTaskDetails.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Contains(GetLabelValuePairString("Vrijeme početka: ", "1.1.2024. 0:00:00"), result);
		}

		[Fact]
		public void GenerateTaskDetails_GivenTaskHasFinishTime_ReturnsStringContainingFinishTime()
		{
			// Arrange
			var task = CreateTestTask();
			task.FinishTime = new DateTime(2024, 1, 1);

			var generateTaskDetails = GetPrivateMethod("GenerateTaskDetails");
			var parameters = new object[] { task };

			// Act
			string result = (string)generateTaskDetails.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Contains(GetLabelValuePairString("Vrijeme završetka: ", "1.1.2024. 0:00:00"), result);
		}

		[Fact]
		public void GenerateTaskDetails_GivenTaskHasFinishTimeAndStartTime_ReturnsStringContainingProjectDuration()
		{
			// Arrange
			var task = CreateTestTask();
			task.StartTime = new DateTime(2024, 1, 1);
			task.FinishTime = new DateTime(2024, 1, 3);

			var generateTaskDetails = GetPrivateMethod("GenerateTaskDetails");
			var parameters = new object[] { task };

			// Act
			string result = (string)generateTaskDetails.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Contains(GetLabelValuePairString("Zadatak je trajao: ", "2 dana, 0h, 0min, 0s"), result);
		}

		[Fact]
		public void GenerateTaskDetails_GivenTaskWasFinishedAfterDeadline_ReturnsStringContainingDelayTime()
		{
			// Arrange
			var task = CreateTestTask();
			task.FinishTime = new DateTime(2024, 1, 3);

			var generateTaskDetails = GetPrivateMethod("GenerateTaskDetails");
			var parameters = new object[] { task };

			// Act
			string result = (string)generateTaskDetails.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Contains(GetLabelValuePairString("Zadatak je kasnio: ", "2 dana, 0h, 0min, 0s"), result);
		}

		[Fact]
		public void GenerateTaskReport_NoTasksInProject_ReturnsEmptyString()
		{
			// Arrange
			var tasks = new List<Task>();
			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTasksByProjectId(1)).Returns(tasks);

			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(new Project { Id = 1 }, taskService, A.Fake<ITeamMemberService>());
			
			var generateTaskReport = GetPrivateMethod("GenerateTaskReport");
			var parameters = new object[] { };
			// Act
			string result = (string)generateTaskReport.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GenerateTaskReport_ProjectHasTasks_ReturnsStringWithTaskDetails()
		{
			// Arrange
			var task1 = new Task { Name = "Task1", Description = "task1", Deadline = new DateTime(2024, 1, 1), TaskPriority = new TaskPriority { Name = "Visok" }, TaskStatus = new TaskStatus { Name = "U tijeku" } };
			var tasks = new List<Task> { task1 };
			var taskService = A.Fake<ITaskService>();
			A.CallTo(() => taskService.GetTasksByProjectId(1)).Returns(tasks);

			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(new Project { Id = 1 }, taskService, A.Fake<ITeamMemberService>());

			var generateTaskReport = GetPrivateMethod("GenerateTaskReport");
			var parameters = new object[] { };

			// Act
			string result = (string)generateTaskReport.Invoke(projectReportPdfContentGenerator, parameters);

			// Assert
			Action[] actions =
{
				() => Assert.Contains("<h2> Zadaci </h2>",result),
				() => Assert.Contains(GetLabelValuePairString("Naziv: ","Task1"),result),
				() => Assert.Contains(GetLabelValuePairString("Opis: ","task1"),result),
				() => Assert.Contains(GetLabelValuePairString("Prioritet: ","Visok"),result),
				() => Assert.Contains(GetLabelValuePairString("Status: ","U tijeku"),result),
				() => Assert.Contains(GetLabelValuePairString("Rok: ","1.1.2024. 0:00:00"),result),
			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateAssigneeList_TaskHasNoAssignees_ReturnsEmptyString()
		{
			// Arrange
			var task = new Task();
			var generateAssigneeList = GetPrivateMethod("GenerateAssigneeList");
			var parameters = new object[] { task};

			// Act
			string result = (string)generateAssigneeList.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal("", result);
		}

		[Fact]
		public void GenerateAssigneeList_TaskHasAssignees_ReturnsStringWithAssigneeNames()
		{
			// Arrange
			var assignees = new List<Assignee> { 
				new Assignee { TeamMember = new TeamMember { User = new User { Username = "Test1" } } },
				new Assignee { TeamMember = new TeamMember { User = new User { Username = "Test2" } } }
				};
			var task = new Task { Assignees=assignees};
			var generateAssigneeList = GetPrivateMethod("GenerateAssigneeList");
			var parameters = new object[] { task };

			string expectedResult = "<br><b>Sudionici: </b><br>" + "Test1<br>" + "Test2<br>";
			// Act
			string result = (string)generateAssigneeList.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Assert.Equal(expectedResult, result);
		}

		[Fact]
		
		public void GenerateCssStyle_ReturnsStringContainingStyleTags()
		{   
			// Arrange
			var generateCssStyle = GetPrivateMethod("GenerateCssStyle");
			var parameters = new object[] {};
			// Act
			string result = (string)generateCssStyle.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Action[] actions =
			{
				() => Assert.Contains("<style>",result),
				() => Assert.Contains("</style>",result),

			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateHeader_ReturnsStringContainingHeaderTags()
		{
			// Arrange
			var generateHeader = GetPrivateMethod("GenerateHeader");
			var parameters = new object[] { };
			// Act
			string result = (string)generateHeader.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Action[] actions =
			{
				() => Assert.Contains("<header>",result),
				() => Assert.Contains("</header>",result),

			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateFooter_ReturnsStringContainingFooterTags()
		{
			// Arrange
			var generateFooter = GetPrivateMethod("GenerateFooter");
			var parameters = new object[] { };
			// Act
			string result = (string)generateFooter.Invoke(CreateBasicProjectReportPdfContentGenerator(), parameters);

			// Assert
			Action[] actions =
			{
				() => Assert.Contains("<footer>",result),
				() => Assert.Contains("</footer>",result),

			};
			Assert.Multiple(actions);
		}

		[Fact]
		public void GenerateContent_ReturnsStringContainingHtmlTags()
		{
			// Arrange
			var project = CreateTestProject();
			var projectReportPdfContentGenerator = new ProjectReportPdfContentGenerator(project, A.Fake<ITaskService>(), A.Fake<ITeamMemberService>() );
			// Act
			string result = projectReportPdfContentGenerator.GenerateContent();

			// Assert
			Action[] actions =
			{
				() => Assert.Contains("<html",result),
				() => Assert.Contains("</html>",result),

			};
			Assert.Multiple(actions);
		}



		private Task CreateTestTask()
		{
			return new Task
			{
				Name = "Test",
				Description = "test",
				TaskPriority = new TaskPriority { Name = "Visoki" },
				TaskStatus = new TaskStatus { Name = "U tijeku" },
				Deadline = new DateTime(2024, 1, 1)
			};

		}

		private Project CreateTestProject()
		{
			return new Project
			{
				Name = "Test",
				Description = "test",
				StartDate = new DateTime(2024, 1, 1),
				Deadline = new DateTime(2024, 1, 10),
				Budget = 1000
			};
		}

		private ProjectReportPdfContentGenerator CreateBasicProjectReportPdfContentGenerator()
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

		private string GetLabelValuePairString(string label, string value)
		{
			return $"<span><b>{label}</b>{value}</span>";
		}

	}
}
