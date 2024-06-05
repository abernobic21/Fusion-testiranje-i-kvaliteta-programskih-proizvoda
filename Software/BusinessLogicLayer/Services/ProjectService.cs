using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class ProjectService
    {

        /// <summary>
        /// Test test
        /// </summary>
        /// <param name="project"> Given project must have one Team member to be added to the database because project shouldn't exist without a project leader.</param>
        public int AddProject(Project project) {
            using (var projectRepository = new ProjectRepository()) 
            {
                return projectRepository.Add(project);
            }
        }

        public List<Project> GetProjectsByUserId(int userId) {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.GetProjectsByUserId(userId).ToList();
            }
        }

        public List<Project>GetProjectsByUserAndProjectRole(int userId, int projectRoleId) {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.GetUserProjectsByUserProjectRole(userId, projectRoleId).ToList();
            }
        }

        public int DeleteProject(Project selectedProject)
        {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.Remove(selectedProject);
            }
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<UnfinishedProjectView> GetUnfinishedProjectsAsViewsByUserId(int userId)
        {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.GetUnfinishedProjectsAsViewsByUserId(userId).ToList();
            }
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<FinishedProjectView> GetFinishedProjectsAsViewsByUserId(int userId)
        {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.GetFinishedProjectsAsViewsByUserId(userId).ToList();
            }
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public Project GetProjectById(int projectId)
        {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.GetProjectById(projectId).AsEnumerable().FirstOrDefault();
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<Project> GetAllInvitations(int userId)
        {
            using (var projectRepository = new ProjectRepository())
            {
                return projectRepository.GetAllInvitations(userId).ToList();
            }
        }

        public int UpdateProject(Project project) {
            using (var projectRepository = new ProjectRepository()) 
            {
                return projectRepository.Update(project);
            }
        }

        public void FinishProject(int projectId) {
            using (var projectRepository = new ProjectRepository()) 
            {
                projectRepository.FinishProject(projectId);
            }
        }

        public List<Project> GetFinishedProjectsByUserIdAndProjectRoleId(int userId, int projectRoleId) {
            using (var projectRepository = new ProjectRepository()) 
            {
                return projectRepository.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId).ToList();
            }
        }
    }
}
