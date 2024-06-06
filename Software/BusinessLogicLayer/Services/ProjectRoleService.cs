using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;


namespace BusinessLogicLayer.Services {


    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class ProjectRoleService {

        IProjectRoleRepository _projectRoleRepository;

        public ProjectRoleService(IProjectRoleRepository projectRoleRepository) {
            _projectRoleRepository = projectRoleRepository;
        }

        public ProjectRole GetProjectLeaderRole() {
                return _projectRoleRepository.GetProjectLeaderRole().AsEnumerable().FirstOrDefault();
        }

        public ProjectRole GetProjectMemberRole() {
                return _projectRoleRepository.GetProjectMemberRole().AsEnumerable().FirstOrDefault();
        }

        public ProjectRole GetProjectRole(int projectRoleId)
        {
                List<ProjectRole> projectRoles = _projectRoleRepository.GetProjectRole(projectRoleId).ToList();
                return projectRoles.FirstOrDefault();
        }
    }
}
