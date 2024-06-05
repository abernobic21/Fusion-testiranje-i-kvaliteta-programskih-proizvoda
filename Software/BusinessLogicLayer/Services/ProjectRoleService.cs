using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace BusinessLogicLayer.Services {


    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class ProjectRoleService {

        public ProjectRole GetProjectLeaderRole() {
            using (var projectRoleRepository = new ProjectRoleRepository()) {
                return projectRoleRepository.GetProjectLeaderRole().AsEnumerable().FirstOrDefault();
            }
        }
        public ProjectRole GetProjectMemberRole() {
            using (var projectRoleRepository = new ProjectRoleRepository()) {
                return projectRoleRepository.GetProjectMemberRole().AsEnumerable().FirstOrDefault();
            }
        }

        public ProjectRole GetProjectRole(int projectRoleId)
        {
            using (var projectRoleRepository = new ProjectRoleRepository())
            {
                List<ProjectRole> projectRoles= projectRoleRepository.GetProjectRole(projectRoleId).ToList();
                    return projectRoles.FirstOrDefault();

            }
        }

    }
}
