using EntitiesLayer;
using System.Collections.Generic;

namespace BusinessLogicLayer.ServiceInterfaces {
    public interface IAttendeeService {
        List<Attendee> GetAllMeetingAttendees(int meetingId);
        List<Attendee> GetNotAttendedMeetingAttendees(int meetingId);
    }
}