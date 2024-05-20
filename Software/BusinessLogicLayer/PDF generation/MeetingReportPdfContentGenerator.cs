using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.PDF_generation {
    public class MeetingReportPdfContentGenerator : PdfContentGenerator {
        private Meeting SelectedMeeting { get; set; }
        public MeetingReportPdfContentGenerator(Meeting selectedMeeting) {
            SelectedMeeting = selectedMeeting;
        }
        public override string GenerateContent() {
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

        protected override string GenerateBody() {
            StringBuilder sb = new StringBuilder();
            sb.Append(GenerateBasicInfoContent());
            sb.Append(GenerateAttendeesTable());
            sb.Append(GenerateReport());
            return sb.ToString();
        }

        private string GenerateReport() {
            StringBuilder sb = new StringBuilder();
            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<span style='white-space: pre-line;'>");
            sb.Append("<b>Zapisnik: </b>");
            sb.Append("<br>");
            sb.Append(SelectedMeeting.Record);
            sb.Append("</span>");
            sb.Append("<br>");

            sb.Append("<br>");
            sb.Append("<br>");
            sb.Append("<br>");
            return sb.ToString();
        }

        private string GenerateAttendeesTable() {
            StringBuilder sb = new StringBuilder();

            var attendeeService = new AttendeeService();

            List<Attendee> attendees = attendeeService.GetAllMeetingAttendees(SelectedMeeting.Id);

            sb.Append("<div class=\"text-center\"><b>Evidencija članova</b></div>");
            sb.Append("<br>");
            sb.Append("<table class=\"horizontal-center\"><tbody>");

            foreach (Attendee attendee in attendees) {
                sb.Append("<tr>");
                sb.Append($"<td>{attendee.TeamMember.User.Username}</td>");
                if (attendee.Attended == true) {
                    sb.Append($"<td>Prisustovao</td>");
                } else {
                    sb.Append($"<td>Nije prisustovao</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");

            return sb.ToString();
        }

        private string GenerateBasicInfoContent() {
            StringBuilder sb = new StringBuilder();

            sb.Append("<span>");
            sb.Append("<b>Naziv sastanka: </b>");
            sb.Append(SelectedMeeting.Subject);
            sb.Append("</span>");
            sb.Append("<br> <br>");

            sb.Append("<span>");
            sb.Append("<b>Opis sastanka: </b>");
            sb.Append(SelectedMeeting.Description);
            sb.Append("</span>");
            sb.Append("<br> <br>");

            sb.Append("<span>");
            sb.Append("<b>Vrijeme početka sastanka: </b>");
            sb.Append(SelectedMeeting.HoldingTime.ToLocalTime());
            sb.Append("</span>");
            sb.Append("<br> <br>");

            if (SelectedMeeting.FinishTime != null) {
                sb.Append("<span>");
                sb.Append("<b>Vrijeme završetka sastanka: </b>");
                sb.Append(SelectedMeeting.FinishTime.Value.ToLocalTime());
                sb.Append("</span>");
                sb.Append("<br> <br>");

            }

            return sb.ToString();
        }
    }
}
