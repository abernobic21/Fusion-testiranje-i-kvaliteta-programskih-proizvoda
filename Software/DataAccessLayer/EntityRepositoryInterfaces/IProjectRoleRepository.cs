using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces {
    public interface IProjectRoleRepository {
        IQueryable<ProjectRole> GetProjectLeaderRole();
        IQueryable<ProjectRole> GetProjectMemberRole();
        int Update(ProjectRole entity);
    }
}