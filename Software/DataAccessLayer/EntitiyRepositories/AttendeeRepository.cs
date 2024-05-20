using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories {
    public class AttendeeRepository : Repository<Attendee> {
        public AttendeeRepository() : base(new DatabaseModel()) {
        }

        public IQueryable<Attendee> GetNotAttendedMeetingAttendees(int meetingId) {
            var query = from a in Entities.Include("TeamMember.User")
                        where a.MeetingId == meetingId && a.Attended == false
                        select a;
            return query;
        }

        public IQueryable<Attendee> GetAllMeetingAttendees(int meetingId) {
            var query = from a in Entities.Include("TeamMember.User")
                        where a.MeetingId == meetingId
                        select a;
            return query;
        }

        public override int Update(Attendee entity) {
            throw new NotImplementedException();
        }
    }
}
