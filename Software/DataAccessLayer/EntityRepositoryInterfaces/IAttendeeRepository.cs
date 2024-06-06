using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces
{
    public interface IAttendeeRepository
    {
        IQueryable<Attendee> GetAllMeetingAttendees(int meetingId);
        IQueryable<Attendee> GetNotAttendedMeetingAttendees(int meetingId);
        int Update(Attendee entity);
    }
}