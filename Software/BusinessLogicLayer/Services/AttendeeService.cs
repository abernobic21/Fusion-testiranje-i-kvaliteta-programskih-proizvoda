using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services {
    public class AttendeeService {
        public List<Attendee> GetNotAttendedMeetingAttendees(int meetingId) {
            using (var attendeeRepository = new AttendeeRepository()) {
                return attendeeRepository.GetNotAttendedMeetingAttendees(meetingId).ToList();
            }
        }

        public List<Attendee> GetAllMeetingAttendees(int meetingId) {
            using (var attendeeRepository = new AttendeeRepository()) {
                return attendeeRepository.GetAllMeetingAttendees(meetingId).ToList();
            }
        }
    }
}
