using EntitiesLayer;
using EntitiesLayer.Views;
using System.Linq;

namespace DataAccessLayer.EntitiyRepositories {
    public interface IProjectRepository {
        int Add(Project entity);
        int FinishProject(int projectId);
        IQueryable<Project> GetAllInvitations(int userId);
        IQueryable<FinishedProjectView> GetFinishedProjectsAsViewsByUserId(int userId);
        IQueryable<Project> GetFinishedProjectsByUserIdAndProjectRoleId(int userId, int projectRoleId);
        IQueryable<Project> GetProjectById(int projectId);
        IQueryable<Project> GetProjectsByUserId(int userId);
        IQueryable<UnfinishedProjectView> GetUnfinishedProjectsAsViewsByUserId(int userId);
        IQueryable<Project> GetUserProjectsByUserProjectRole(int userId, int projectRoleId);
        int Remove(Project entity);
        int Update(Project entity);
    }
}