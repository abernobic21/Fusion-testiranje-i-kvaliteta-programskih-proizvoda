using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.PDF_generation
{
	/// <summary>
	/// <Author>Nino Lončar</Author>
	/// </summary>
	public class ProjectReportPdfContentGenerator : PdfContentGenerator
	{
		private Project SelectedProject { get; set; }
		public ProjectReportPdfContentGenerator(Project selectedProject)
		{
			SelectedProject = selectedProject;
		}
		public override string GenerateContent()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append("<html lang=\"hr\">");

			sb.Append("<head> <meta charset=\"UTF-8\"/>");
			sb.Append(GenerateCssStyle());
			sb.Append("</head> <body>");

			sb.Append(GenerateHeader());
			sb.Append(GenerateBody());
			sb.Append(GenerateFooter());

			sb.Append("</body> </html>");

			return sb.ToString();
		}


		protected override string GenerateBody()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(GenerateProjectInfo());
			sb.Append(GenerateTeamMembersTable());
			sb.Append(GenerateTaskReport());
			return sb.ToString();

		}
		private string GenerateProjectInfo()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(GenerateLabelValuePairString("Naziv projekta: ", SelectedProject.Name));
			sb.Append(GenerateLabelValuePairString("Opis projekta: ", SelectedProject.Description));
			sb.Append(GenerateLabelValuePairString("Datum početka: ", FormatDate(SelectedProject.StartDate)));
			sb.Append(GenerateLabelValuePairString("Datum završetka: ", FormatDate(SelectedProject.FinishDate)));
			sb.Append(GenerateLabelValuePairString("Rok: ", FormatDate(SelectedProject.Deadline)));

			sb.Append(GenerateTimeSpanInDaysString("Projekt je trajao: ", SelectedProject.GetProjectDuration()));
			sb.Append(GenerateTimeSpanInDaysString("Projekt je kasnio: ", SelectedProject.GetProjectDelay()));

			sb.Append(GenerateLabelValuePairString("Budžet: ", SelectedProject.Budget.ToString()));
			
			decimal expenses;
			using (var taskRepository = new TaskRepository())
			{
				var taskService = new TaskService(taskRepository);
				expenses = taskService.GetTaskExpensesSumByProjectId(SelectedProject.Id);
			}
			sb.Append(GenerateLabelValuePairString("Troškovi: ", expenses.ToString()));

			decimal difference = (decimal)(SelectedProject.Budget - expenses);
			sb.Append(GenerateDiffernceString(difference));

			sb.Append("<br><br><br>");

			return sb.ToString();
		}

		private string GenerateLabelValuePairString(string label, string value)
		{
			string labelValuePair = "";

			if (!string.IsNullOrEmpty(value))
			{
				labelValuePair= $"<span><b>{label}</b>{value}</span><br>";
			}
			return labelValuePair;
		}

		private string GenerateDiffernceString(decimal difference)
		{
			string cssClass = "";

			if (difference > 0)
			{
				cssClass = "green-text";
			}
			else if (difference < 0)
			{
				cssClass = "red-text";
			}

			string differnceString = $"<b>Razlika: </b><span class=\"{cssClass}\">{difference}</span><br>";

			return differnceString;
		}

		private string GenerateTimeSpanInDaysString(string label, TimeSpan? duration)
		{
			string durationString = "";
			if (duration.HasValue && duration.Value.TotalDays > 0)
			{
				durationString = GenerateLabelValuePairString(label, $"{duration.Value.TotalDays} dana");
			}
			return durationString;
		}

		private string FormatDate(DateTime? date)
		{
			if (date != null)
			{
				return date.Value.ToShortDateString();
			}
			else
			{
				return "";
			}
		}
		private string GenerateTeamMembersTable()
		{
			List<TeamMember> teamMembers;

            using (var teamMemberRepository = new TeamMemberRepository()) 
			{
				var teamMemberService = new TeamMemberService(teamMemberRepository);
				teamMembers = teamMemberService.GetTeamMembersByProjectId(SelectedProject.Id);
			}
			StringBuilder sb = new StringBuilder();

			sb.Append("<div class=\"text-center\"><b>Projektni tim</b> </div>");
			sb.Append("<br>");
			sb.Append("<table class=\"horizontal-center\"> <tbody>");

			foreach (TeamMember teamMember in teamMembers)
			{
				sb.Append(GenerateTeamMemberTableRow(teamMember.User.Username, teamMember.ProjectRole.Name));
			}

			sb.Append("</tbody> </table>");
			return sb.ToString();
		}

		private string GenerateTeamMemberTableRow(string username, string roleName)
		{
			return $"<tr> <td> {username} </td> <td> {roleName} </td> </tr>";
		}

		private string GenerateTaskReport()
		{
			List<Task> tasks;
			using (var taskRepository = new TaskRepository())
			{
				var taskService = new TaskService(taskRepository);
				tasks = taskService.GetTasksByProjectId(SelectedProject.Id);
			}


			StringBuilder sb = new StringBuilder();

			sb.Append("<br> <br> <br>");
			sb.Append("<h2> Zadaci </h2>");
			sb.Append("<br> <hr>");


			foreach (Task task in tasks)
			{

				sb.Append(GenerateTaskDetails(task));
				sb.Append(GenerateAssigneeList(task));
				sb.Append("<hr>");
			}

			sb.Append("<br> <br>");
			return sb.ToString();
		}
		private string GenerateTaskDetails(Task task)
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(GenerateLabelValuePairString("Naziv: ", task.Name));
			sb.Append(GenerateLabelValuePairString("Opis: ", task.Description));
			sb.Append(GenerateLabelValuePairString("Prioritet: ", task.TaskPriority.Name));
			sb.Append(GenerateLabelValuePairString("Status: ", task.TaskStatus.Name));

			if (task.StartTime != null)
				sb.Append(GenerateLabelValuePairString("Vrijeme početka: ", task.StartTime.ToString()));
			
			if (task.FinishTime != null)
				sb.Append(GenerateLabelValuePairString("Vrijeme završetka: ", task.FinishTime.ToString()));

			if (task.StartTime != null && task.FinishTime != null)
				sb.Append(GenerateLabelValuePairString("Zadatak je trajao: ", $"{GetTimeSpanString(task.GetTaskDuration().Value)}"));
			
			var taskDelay = task.GetTaskDelay();
			if (taskDelay != null && taskDelay.Value.TotalHours > 0)
				sb.Append(GenerateLabelValuePairString("Zadatak je kasnio: ", $"{GetTimeSpanString(taskDelay.Value)}"));

			sb.Append(GenerateLabelValuePairString("Rok: ", task.Deadline.Value.ToString()));

			return sb.ToString();
		}

		private string GenerateAssigneeList(Task task) {
			
			StringBuilder sb = new StringBuilder();

			sb.Append($"<br><b>Sudionici: </b><br>");

			foreach (Assignee assignee in task.Assignees)
			{

				sb.Append($"{assignee.TeamMember.User.Username}<br>");

			}
			return sb.ToString();
		}
		private string GetTimeSpanString(TimeSpan timeSpan)
		{
			return $"{timeSpan.Days} dana, {timeSpan.Hours}h, {timeSpan.Minutes}min, {timeSpan.Seconds}s";
		}

		protected override string GenerateCssStyle()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.GenerateCssStyle());
			sb.Append("<style>");
			sb.Append(".red-text { color: red;}");
			sb.Append(".green-text { color: green;}");
			sb.Append("</style>");
			return sb.ToString();
		}
	}
}
