using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces {
    public interface IProjectRoleRepository {
        IQueryable<ProjectRole> GetProjectLeaderRole();
        IQueryable<ProjectRole> GetProjectMemberRole();
        IQueryable<ProjectRole> GetProjectRole(int projectRoleId);
        int Update(ProjectRole entity);
    }
}