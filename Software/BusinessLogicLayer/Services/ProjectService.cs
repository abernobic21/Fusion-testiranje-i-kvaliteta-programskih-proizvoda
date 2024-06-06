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
        IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository) {
            _projectRepository = projectRepository;
        }

        /// <summary>
        /// Test test
        /// </summary>
        /// <param name="project"> Given project must have one Team member to be added to the database because project shouldn't exist without a project leader.</param>
        public int AddProject(Project project) {
                return _projectRepository.Add(project);
        }

        public List<Project> GetProjectsByUserId(int userId) {
                return _projectRepository.GetProjectsByUserId(userId).ToList();
        }

        public List<Project>GetProjectsByUserAndProjectRole(int userId, int projectRoleId) {
                return _projectRepository.GetUserProjectsByUserProjectRole(userId, projectRoleId).ToList();
        }

        public int DeleteProject(Project selectedProject)
        {
                return _projectRepository.Remove(selectedProject);
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<UnfinishedProjectView> GetUnfinishedProjectsAsViewsByUserId(int userId)
        {
                return _projectRepository.GetUnfinishedProjectsAsViewsByUserId(userId).ToList();
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<FinishedProjectView> GetFinishedProjectsAsViewsByUserId(int userId)
        {
                return _projectRepository.GetFinishedProjectsAsViewsByUserId(userId).ToList();
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public Project GetProjectById(int projectId)
        {
                return _projectRepository.GetProjectById(projectId).AsEnumerable().FirstOrDefault();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<Project> GetAllInvitations(int userId)
        {
                return _projectRepository.GetAllInvitations(userId).ToList();
        }

        public int UpdateProject(Project project) {
                return _projectRepository.Update(project);
        }

        public void FinishProject(int projectId) {
                _projectRepository.FinishProject(projectId);
        }

        public List<Project> GetFinishedProjectsByUserIdAndProjectRoleId(int userId, int projectRoleId) {
                return _projectRepository.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId).ToList();
        }
    }
}
