using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntitiyRepositories
{
    public class MeetingRepository : Repository<Meeting>, IMeetingRepository
    {
        public MeetingRepository() : base(new DatabaseModel())
        {
        }

        public IQueryable<Meeting> GetScheaduledMeetingsByProjectId(int projectId)
        {
            var query = from m in Entities.Include("Project")
                        where m.FinishTime == null && m.ProjectId == projectId
                        select m;
            return query;
        }

        public IQueryable<Meeting> GetFinishedMeetingsByProjectId(int projectId)
        {
            var query = from m in Entities.Include("Project")
                        where m.FinishTime != null && m.ProjectId == projectId
                        select m;
            return query;
        }

        public override int Remove(Meeting entity)
        {
            Meeting meetingToDelete = Entities.SingleOrDefault(p => p.Id == entity.Id);
            if (meetingToDelete != null)
            {
                Context.Attendees.RemoveRange(meetingToDelete.Attendees);
                Entities.Attach(meetingToDelete);
                Entities.Remove(meetingToDelete);
                return SaveChanges();
            }

            return 0;
        }

        public override int Update(Meeting entity)
        {
            var existingMeeting = Entities.SingleOrDefault(m => m.Id == entity.Id);
            if (existingMeeting == null)
                return SaveChanges();
            existingMeeting.Description = entity.Description;
            existingMeeting.Record = entity.Record;
            existingMeeting.FinishTime = entity.FinishTime;
            foreach (var attendee in existingMeeting.Attendees)
            {
                foreach (var updatedAttendee in entity.Attendees)
                {
                    if (attendee.TeamMemberUserId == updatedAttendee.TeamMemberUserId &&
                               attendee.MeetingId == updatedAttendee.MeetingId)
                    {
                        attendee.Attended = true;
                    }
                }
            }
            return SaveChanges();
        }

        public IQueryable<Meeting> GetAllIncomingMeetingsByUserId(int userId)
        {
            var query = from m in Entities.Include("Project")
                        where !m.Project.Finished
                        && m.FinishTime == null
                        && m.Attendees.Any(a => a.TeamMember.UserId == userId)
                        && m.Attendees.Any(a => a.TeamMemberProjectId == m.ProjectId)
                        && m.Attendees.Any(a => a.MeetingId == m.Id)
                        select m;
            return query;
        }
    }
}
