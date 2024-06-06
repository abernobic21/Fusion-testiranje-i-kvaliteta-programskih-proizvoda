using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces
{
    public interface IMeetingRepository
    {
        int Add(Meeting entity);
        IQueryable<Meeting> GetAllIncomingMeetingsByUserId(int userId);
        IQueryable<Meeting> GetFinishedMeetingsByProjectId(int projectId);
        IQueryable<Meeting> GetScheaduledMeetingsByProjectId(int projectId);
        int Remove(Meeting entity);
        int Update(Meeting entity);
    }
}