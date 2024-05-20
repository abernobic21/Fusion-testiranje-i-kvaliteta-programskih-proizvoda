using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace BusinessLogicLayer.PDF_generation
{
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class ProjectReportPdfContentGenerator : PdfContentGenerator
    {
        private Project SelectedProject { get; set; }

        public ProjectReportPdfContentGenerator(Project selectedProject) {
        SelectedProject = selectedProject;
        }
        public override string GenerateContent()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<html lang=\"hr\">");

            sb.Append("<head>");
            sb.Append("<meta charset=\"UTF-8\"/>");
            sb.Append(GenerateCssStyle());
            sb.Append("</head>");

            sb.Append("<body>");

            sb.Append(GenerateHeader());
            sb.Append(GenerateBody());
            sb.Append(GenerateFooter());

            sb.Append("</body>");

            sb.Append("</html>");

            return sb.ToString();
        }


        protected override string GenerateBody()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(GenerateBasicInfoContent());
            sb.Append(GenerateTeamMembersTable());
            sb.Append(GenerateTaskReport());
            return sb.ToString();

        }
        private string GenerateBasicInfoContent()
        {

            var taskService = new TaskService();

            StringBuilder sb = new StringBuilder();

            sb.Append("<span>");
            sb.Append("<b>Naziv projekta: </b>");
            sb.Append(SelectedProject.Name);
            sb.Append("</span>");
            sb.Append("<br>");

            sb.Append("<span>");
            sb.Append("<b>Opis projekta: </b>");
            sb.Append(SelectedProject.Description);
            sb.Append("</span>");
            sb.Append("<br>");


            sb.Append("<span>");
            sb.Append("<b>Datum početka: </b>");
            sb.Append(SelectedProject.StartDate.GetValueOrDefault().ToLocalTime().ToShortDateString());
            sb.Append("</span>");
            sb.Append("</br>");

            if (SelectedProject.FinishDate != null)
            {
                sb.Append("<span>");
                sb.Append("<b>Datum završetka: </b>");
                sb.Append(SelectedProject.FinishDate.GetValueOrDefault().ToLocalTime().ToShortDateString());
                sb.Append("</span>");
                sb.Append("</br>");
            }

            sb.Append("<span >");
            sb.Append("<b>Rok: </b>");
            sb.Append(SelectedProject.Deadline.GetValueOrDefault().ToLocalTime().ToShortDateString());
            sb.Append("</span>");
            sb.Append("<br>");

            TimeSpan? projectDuration = SelectedProject.GetProjectDuration();
            if (projectDuration != null && projectDuration.Value.TotalDays>0)
            {
                sb.Append("<span>");
                sb.Append("<b>Projekt je trajao: </b>");
                sb.Append($"{projectDuration.Value.TotalDays} dana");
                sb.Append("</span>");
                sb.Append("<br>");
            }

            TimeSpan? projectDelay = SelectedProject.GetProjectDelay();
            if (projectDelay != null && projectDelay.Value.TotalDays > 0)
            {
                sb.Append("<span>");
                sb.Append("<b>Projekt je kasnio: </b>");
                sb.Append($"{projectDelay.Value.TotalDays} dana");
                sb.Append("</span>");
                sb.Append("<br>");

            }


            sb.Append("<span>");
            sb.Append("<b>Budžet: </b>");
            sb.Append($"{SelectedProject.Budget}");
            sb.Append("</span>");
            sb.Append("<br>");

            decimal expenses = taskService.GetTaskExpensesSumByProjectId(SelectedProject.Id);

            sb.Append("<span>");
            sb.Append("<b>Troškovi: </b>");
            sb.Append($"{expenses}");
            sb.Append("</span>");
            sb.Append("<br>");

            decimal difference = (decimal)(SelectedProject.Budget - expenses);


            sb.Append("<b>Razlika: </b>");
            if (difference > 0)
            {
                sb.Append("<span class=\"green-text\">");
                sb.Append($"{difference}");
            }
            else if((difference < 0))
            {
                sb.Append("<span class=\"red-text\">");
                sb.Append($"{difference}");
            }
            else
            {
                sb.Append("<span>");
                sb.Append($"{difference}");
            }
            sb.Append("</span>");
            sb.Append("<br>");

            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<br>");
            return sb.ToString();
        }

        private string GenerateTeamMembersTable()
        {
            var teamMemberService = new TeamMemberService();

            List<TeamMember> teamMembers = teamMemberService.GetTeamMembersByProjectId(SelectedProject.Id);

            StringBuilder sb = new StringBuilder();

            sb.Append("<div class=\"text-center\"><b>Projektni tim</b></div>");
            sb.Append("<br>");
            sb.Append("<table class=\"horizontal-center\"><tbody>");

            foreach(TeamMember teamMemmber in teamMembers)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{teamMemmber.User.Username}</td>");
                sb.Append($"<td>{teamMemmber.ProjectRole.Name}</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");
            return sb.ToString();
        }


        private string GenerateTaskReport()
        {
            var taskService = new TaskService();

            List<Task> tasks = taskService.GetTasksByProjectId(SelectedProject.Id);

            StringBuilder sb = new StringBuilder();

            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<br>");

            sb.Append("<h2>Zadaci</h2>");
            sb.Append("<br>");
            sb.Append("<hr>");

            foreach (Task task in tasks)
            {
                sb.Append($"<b>Naziv: </b>{task.Name} <br>");
                sb.Append($"<b>Opis: </b>{task.Description}<br>");
                sb.Append($"<b>Prioritet: </b>{task.TaskPriority.Name}<br>");
                sb.Append($"<b>Status: </b>{task.TaskStatus.Name}<br>");


                if (task.StartTime != null)
                {
                    sb.Append("<b>Vrijeme početka: </b>");
                    sb.Append(task.StartTime.Value.ToLocalTime());
                    sb.Append("</br>");
                }
                if (task.FinishTime != null)
                {
                    sb.Append("<span>");
                    sb.Append("<b>Vrijeme završetka: </b>");
                    sb.Append(task.FinishTime.Value.ToLocalTime());
                    sb.Append("</span>");
                    sb.Append("</br>");
                }

                if (task.StartTime != null && task.FinishTime != null)
                {
                    sb.Append("<span>");
                    sb.Append("<b>Zadatak je trajao: </b>");
                    sb.Append($"{GetTimeSpanString(task.GetTaskDuration().Value)}");
                    sb.Append("</span>");
                    sb.Append("</br>");
                }

                var taskDelay = task.GetTaskDelay();
               if (taskDelay != null && taskDelay.Value.TotalHours>0)
                {
                    sb.Append("<span>");
                    sb.Append("<b>Zadatak je kasnio: </b>");
                    sb.Append($"{GetTimeSpanString(taskDelay.Value)}");
                    sb.Append("</span>");
                    sb.Append("</br>");
                }

                sb.Append("<span >");
                sb.Append("<b>Rok: </b>");
                sb.Append(task.Deadline.Value.ToLocalTime());
                sb.Append("</span>");


                sb.Append("<br>");
                sb.Append($"<b>Sudionici: </b><br>");

                foreach(Assignee assignee in task.Assignees)
                {

                    sb.Append($"{assignee.TeamMember.User.Username}<br>");

                }
                sb.Append("<hr>");
            }

            sb.Append("<br>");
            sb.Append("<br>");
            return sb.ToString();
        }

        private string GetTimeSpanString(TimeSpan timeSpan)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{timeSpan.Days} dana, ");
            sb.Append($"{timeSpan.Hours}h, ");
            sb.Append($"{timeSpan.Minutes}min, ");
            sb.Append($"{timeSpan.Seconds}s ");
            return sb.ToString();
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
