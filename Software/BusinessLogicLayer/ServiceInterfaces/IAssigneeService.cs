using EntitiesLayer;
using EntitiesLayer.Views;
using System.Collections.Generic;

namespace BusinessLogicLayer.Services
{
	public interface IAssigneeService
	{
		int AddAssignees(List<Assignee> assignees);
		Assignee GetAssignee(int taskId, int userId);
		List<AssigneeView> GetAssigneesAsViewsByTaskId(int taskId);
	}
}