using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;

namespace BusinessLogicLayer.Authorization {
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public static class ProjectAuthorizer {
        public static ProjectRole UsersProjectRole { get; set; }

        public static void SetProjectRole(int projectId) {
            TeamMember teamMember;
            int userId = Authenticator.LoggedInUser.Id;

            using (var teamMemberRepository = new TeamMemberRepository()) 
            {
                var teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMember = teamMemberService.GetTeamMember(userId, projectId);
            }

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
