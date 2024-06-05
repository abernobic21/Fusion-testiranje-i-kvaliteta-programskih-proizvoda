using BusinessLogicLayer.Email_classes;
using DataAccessLayer.EntitiyRepositories;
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

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public TeamMember GetTeamMember(int userId, int projectId)
        {
            using (var teamMemberRepository = new TeamMemberRepository())
            {
                return teamMemberRepository.GetTeamMember(userId, projectId).AsEnumerable().FirstOrDefault();
            }      
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<TeamMember> GetTeamMembersByProjectId(int projectId) 
        {
            using (var teamMemberRepository = new TeamMemberRepository()) 
            {

                return teamMemberRepository.GetTeamMembersByProjectId(projectId).ToList();
            }
        }


        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<TeamMember> GetProjectTeamMembers(int projectId) {
            using (var teamMemberRepository = new TeamMemberRepository()) {
                return teamMemberRepository.GetProjectTeamMembers(projectId).ToList();
            }
        }
        
        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AddTeamMember(User user, Project project)
        {
            using (var teamMemberRepository = new TeamMemberRepository())
            {
                return teamMemberRepository.AddTeamMember(user.Id, project.Id);
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AcceptInvitation(int userId, int projectId)
        {
            using (var teamMemberRepository = new TeamMemberRepository())
            {
                return teamMemberRepository.AcceptInvitation(userId, projectId);
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int RejectInvitation(int userId, int projectId)
        {
            using (var teamMemberRepository = new TeamMemberRepository())
            {
                return teamMemberRepository.RejectInvitation(userId, projectId);
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int RemoveTeamMember(TeamMember teamMember)
        {
            using (var teamMemberRepository = new TeamMemberRepository())
            {
                return teamMemberRepository.Remove(teamMember);
            }
        }

        

    }
}
