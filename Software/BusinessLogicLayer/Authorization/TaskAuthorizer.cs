using BusinessLogicLayer.Services;

namespace BusinessLogicLayer.Authorization
{
	/// <summary>
	/// <Author>Nino Lončar</Author>
	/// </summary>
	public class TaskAuthorizer
	{
		private readonly AssigneeService assigneeService = new AssigneeService();

		public bool CheckIfUserIsAssignee(int taskId)
		{
			int userId = Authenticator.LoggedInUser.Id;
			var assignee = assigneeService.GetAssignee(taskId, userId);

			return assignee != null;
		}
	}
}
