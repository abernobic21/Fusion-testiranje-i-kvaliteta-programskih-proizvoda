using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.PDF_generation
{
    public class MeetingReportPdfContentGenerator : PdfContentGenerator
    {
        private Meeting SelectedMeeting { get; set; }
        public MeetingReportPdfContentGenerator(Meeting selectedMeeting)
        {
            SelectedMeeting = selectedMeeting;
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
            sb.Append(GenerateAttendeesTable());
            sb.Append(GenerateReport());
            return sb.ToString();
        }

        private string GenerateReport()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<span style='white-space: pre-line;'>");
            sb.Append("<b>Zapisnik: </b>");
            sb.Append("<br>");
            AddRecord(sb);
            sb.Append("</span>");
            sb.Append("<br>");

            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<br>");
            return sb.ToString();
        }

        private string GenerateAttendeesTable()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<div class=\"text-center\"><b>Evidencija članova</b></div>");
            sb.Append("<br>");
            sb.Append("<table class=\"horizontal-center\"><tbody>");


            using (var attendeeRepository = new AttendeeRepository())
            {
                var attendeeService = new AttendeeService(attendeeRepository);

                List<Attendee> attendees = attendeeService.GetAllMeetingAttendees(SelectedMeeting.Id);

                foreach (Attendee attendee in attendees)
                {
                    sb.Append("<tr>");
                    sb.Append($"<td>{attendee.TeamMember.User.Username}</td>");
                    if (attendee.Attended == true)
                    {
                        sb.Append($"<td>Prisustovao</td>");
                    }
                    else
                    {
                        sb.Append($"<td>Nije prisustovao</td>");
                    }
                    sb.Append("</tr>");
                }
            }

            sb.Append("</tbody></table>");

            return sb.ToString();
        }

        private string GenerateBasicInfoContent()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<span>");
            sb.Append("<b>Naziv sastanka: </b>");
            sb.Append(SelectedMeeting.Subject);
            sb.Append("</span>");
            sb.Append("<br> <br>");

            sb.Append("<span>");
            sb.Append("<b>Opis sastanka: </b>");
            AddDescription(sb);
            sb.Append("</span>");
            sb.Append("<br> <br>");

            sb.Append("<span>");
            sb.Append("<b>Vrijeme početka sastanka: </b>");
            sb.Append(SelectedMeeting.HoldingTime.ToString());
            sb.Append("</span>");
            sb.Append("<br> <br>");

            if (SelectedMeeting.FinishTime != null)
            {
                sb.Append("<span>");
                sb.Append("<b>Vrijeme završetka sastanka: </b>");
                sb.Append(SelectedMeeting.FinishTime.Value.ToString());
                sb.Append("</span>");
                sb.Append("<br> <br>");

            }

            return sb.ToString();
        }

        private void AddDescription(StringBuilder sb)
        {
            string description = SelectedMeeting.Description;

            var descriptionWords = description.Split(' ');

            foreach (string word in descriptionWords)
            {
                if (word.Length > 50)
                {
                    SliceWord(sb, word);
                }
                else
                {
                    sb.Append(word);
                }
                sb.Append(" ");
            }
        }

        private void AddRecord(StringBuilder sb)
        {
            string record = SelectedMeeting.Record;

            var recordWords = record.Split(' ');

            foreach (string word in recordWords)
            {
                if (word.Length > 50)
                {
                    SliceWord(sb, word);
                }
                else
                {
                    sb.Append(word);
                }
                sb.Append(" ");
            }
        }

        private void SliceWord(StringBuilder sb, string wordToSlice)
        {
            const int maximumWordLenght = 50;
            while (wordToSlice.Length > maximumWordLenght)
            {
                sb.Append(wordToSlice.Substring(0, maximumWordLenght));
                sb.Append("<br>");
                wordToSlice = wordToSlice.Substring(maximumWordLenght);
            }
            sb.Append(" ");
            sb.Append(wordToSlice);
        }
    }
}
