using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces
{
	public interface ITaskRepository
	{
		int Add(Task entity);
		IQueryable<Task> GetAllUserTasks(int projectId, int userId);
		int GetProjectTasksCountByStatus(int projectId, int statusId);
		Task GetTaskByProjectIdAndName(int projectId, string name);
		decimal GetTaskExpensesSumByProjectId(int projectId);
		IQueryable<Task> GetTasksByProjectId(int projectId);
		IQueryable<Task> GetTasksByProjectIdAndTaskStatusId(int projectId, int taskStatusId);
		IQueryable<Task> GetTasksByProjectIdAndUserIdAndTaskStatusId(int projectId, int userId, int taskStatusId);
		int GetTasksCountByProjectIdAndStatus(int projectId, int statusId);
		IQueryable<Task> GetTasksWithExpensesByProjectId(int projectId);
		int Remove(Task entity);
		int Update(Task entity);
	}
}