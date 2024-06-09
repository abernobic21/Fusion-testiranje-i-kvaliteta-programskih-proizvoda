using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;

namespace BusinessLogicLayer.Authorization
{
	/// <summary>
	/// <Author>Nino Lončar</Author>
	/// </summary>
	public class TaskAuthorizer
	{
		private IAssigneeService _assigneeService;
		public TaskAuthorizer(IAssigneeService assigneeService)
		{
			_assigneeService = assigneeService;
		}

		public bool CheckIfUserIsAssignee(int userId ,int taskId)
		{
			var assignee = _assigneeService.GetAssignee(taskId, userId);

            return assignee != null;
            
        }
	}
}
