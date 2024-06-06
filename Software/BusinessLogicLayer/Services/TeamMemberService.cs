using BusinessLogicLayer.Email_classes;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EmailTest;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class TeamMemberService
    {
        ITeamMemberRepository _teamMemberRepository;
        public TeamMemberService(ITeamMemberRepository teamMemberRepository) 
        {
            _teamMemberRepository = teamMemberRepository;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public TeamMember GetTeamMember(int userId, int projectId)
        {
                return _teamMemberRepository.GetTeamMember(userId, projectId).AsEnumerable().FirstOrDefault();    
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<TeamMember> GetTeamMembersByProjectId(int projectId) 
        {
                return _teamMemberRepository.GetTeamMembersByProjectId(projectId).ToList();
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<TeamMember> GetProjectTeamMembers(int projectId) 
        {
                return _teamMemberRepository.GetProjectTeamMembers(projectId).ToList();
        }
        
        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AddTeamMember(User user, Project project)
        {
                return _teamMemberRepository.AddTeamMember(user.Id, project.Id);  
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AcceptInvitation(int userId, int projectId)
        {
                return _teamMemberRepository.AcceptInvitation(userId, projectId);
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int RejectInvitation(int userId, int projectId)
        {
                return _teamMemberRepository.RejectInvitation(userId, projectId);
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int RemoveTeamMember(TeamMember teamMember)
        {
                return _teamMemberRepository.Remove(teamMember);
        }
    }
}
