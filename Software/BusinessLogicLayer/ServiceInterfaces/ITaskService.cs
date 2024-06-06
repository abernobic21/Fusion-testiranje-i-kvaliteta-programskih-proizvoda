using EntitiesLayer;
using System.Collections.Generic;

namespace BusinessLogicLayer.ServiceInterfaces
{
	public interface ITaskService
	{
		int AddTask(Task task);
		List<Task> GetAllUserTasks(int projectId, int userId);
		Task GetTaskByProjectIdAndName(int projectId, string name);
		decimal GetTaskExpensesSumByProjectId(int projectId);
		List<Task> GetTasksByProjectId(int projectId);
		List<Task> GetTasksByProjectIdAndTaskStatusId(int projectId, int taskStatusId);
		List<Task> GetTasksByProjectIdAndUserIdAndTaskStatusId(int projectId, int userId, int taskStatusId);
		int GetTasksCountByProjectIdAndStatus(int projectId, int taskStatusId);
		List<Task> GetTasksWithExpensesByProjectId(int projectId);
		int RemoveTask(Task task);
		bool Update(Task task);
	}
}