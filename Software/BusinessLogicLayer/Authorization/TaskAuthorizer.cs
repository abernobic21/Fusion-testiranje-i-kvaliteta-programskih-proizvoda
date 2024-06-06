using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;

namespace BusinessLogicLayer.Authorization
{
	/// <summary>
	/// <Author>Nino Lončar</Author>
	/// </summary>
	public class TaskAuthorizer
	{
		public bool CheckIfUserIsAssignee(int taskId)
		{
			int userId = Authenticator.LoggedInUser.Id;

			using (var assigneeRepository = new AssigneeRepository()) {
				var assigneeService = new AssigneeService(assigneeRepository);
				var assignee = assigneeService.GetAssignee(taskId, userId);

                return assignee != null;
            }
        }
	}
}
