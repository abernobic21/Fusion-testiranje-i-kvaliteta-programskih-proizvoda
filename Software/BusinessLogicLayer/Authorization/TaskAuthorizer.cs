using BusinessLogicLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
