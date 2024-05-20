using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public static class ProjectAuthorizer
    {
        public static ProjectRole UsersProjectRole { get; set; }

        public static void SetProjectRole( int projectId )
        {
            int userId = Authenticator.LoggedInUser.Id;

            var teamMemberService = new TeamMemberService();

            var teamMember = teamMemberService.GetTeamMember(userId, projectId);

            if (teamMember != null)
            {
                UsersProjectRole = teamMember.ProjectRole;
            }

            }

        public static void ResetProjectRole()
        {
            UsersProjectRole = null;
        }

        public static bool IsProjectLeader()
        {
            return UsersProjectRole != null && UsersProjectRole.Name == "Voditelj";
        }

    }
}
