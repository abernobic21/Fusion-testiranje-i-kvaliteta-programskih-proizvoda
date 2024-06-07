using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;

namespace BusinessLogicLayer.Authorization {
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public static class ProjectAuthorizer {
        public static ProjectRole UsersProjectRole { get; set; }

        public static void SetProjectRole(int projectId, ITeamMemberService teamMemberService) {
            TeamMember teamMember;
            int userId = Authenticator.LoggedInUser.Id;

            teamMember = teamMemberService.GetTeamMember(userId, projectId);

            if (teamMember != null) {
                UsersProjectRole = teamMember.ProjectRole;
            }
        }

        public static void ResetProjectRole() {
            UsersProjectRole = null;
        }

        public static bool IsProjectLeader() {
            return UsersProjectRole != null && UsersProjectRole.Name == "Voditelj";
        }

    }
}
