using EntitiesLayer;
using System.Collections.Generic;

namespace BusinessLogicLayer.ServiceInterfaces
{
	public interface ITeamMemberService
	{
		int AcceptInvitation(int userId, int projectId);
		int AddTeamMember(User user, Project project);
		List<TeamMember> GetProjectTeamMembers(int projectId);
		TeamMember GetTeamMember(int userId, int projectId);
		List<TeamMember> GetTeamMembersByProjectId(int projectId);
		int RejectInvitation(int userId, int projectId);
		int RemoveTeamMember(TeamMember teamMember);
	}
}