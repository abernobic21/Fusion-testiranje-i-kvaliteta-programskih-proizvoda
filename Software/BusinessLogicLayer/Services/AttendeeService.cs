using BusinessLogicLayer.ServiceInterfaces;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services {
    public class AttendeeService : IAttendeeService {
        private IAttendeeRepository _attendeeRepository;

        public AttendeeService(IAttendeeRepository attendeeRepository) {
            _attendeeRepository = attendeeRepository;
        }

        public List<Attendee> GetNotAttendedMeetingAttendees(int meetingId) {
            return _attendeeRepository.GetNotAttendedMeetingAttendees(meetingId).ToList();
        }

        public List<Attendee> GetAllMeetingAttendees(int meetingId) {
            return _attendeeRepository.GetAllMeetingAttendees(meetingId).ToList();
        }
    }
}
