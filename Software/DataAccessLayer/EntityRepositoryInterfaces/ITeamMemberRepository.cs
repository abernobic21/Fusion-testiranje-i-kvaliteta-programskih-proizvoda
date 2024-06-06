using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces {
    public interface ITeamMemberRepository {
        int AcceptInvitation(int userId, int projectId);
        int AddTeamMember(int userId, int projectId);
        IQueryable<TeamMember> GetProjectTeamMembers(int projectId);
        IQueryable<TeamMember> GetTeamMember(int userId, int projectId);
        IQueryable<TeamMember> GetTeamMembersByProjectId(int projectId);
        int RejectInvitation(int userId, int projectId);
        int Remove(TeamMember entity);
        int Update(TeamMember entity);
    }
}