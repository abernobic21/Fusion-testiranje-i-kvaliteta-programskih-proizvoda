using BusinessLogicLayer.ServiceInterfaces;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;



namespace BusinessLogicLayer.Services
{
	public class TaskService : ITaskService
	{
		private ITaskRepository _taskRepository;
		public TaskService(ITaskRepository taskRepository)
		{
			_taskRepository = taskRepository;
		}

		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public List<Task> GetTasksByProjectId(int projectId)
		{
			return _taskRepository.GetTasksByProjectId(projectId).ToList();
		}


		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public List<Task> GetTasksByProjectIdAndTaskStatusId(int projectId, int taskStatusId)
		{
			return _taskRepository.GetTasksByProjectIdAndTaskStatusId(projectId, taskStatusId).ToList();
		}

		public int GetTasksCountByProjectIdAndStatus(int projectId, int taskStatusId)
		{
			return _taskRepository.GetTasksCountByProjectIdAndStatus(projectId, taskStatusId);
		}
		public List<Task> GetTasksWithExpensesByProjectId(int projectId)
		{
			return _taskRepository.GetTasksWithExpensesByProjectId(projectId).ToList();
		}



		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public decimal GetTaskExpensesSumByProjectId(int projectId)
		{
			return _taskRepository.GetTaskExpensesSumByProjectId(projectId);
		}

		public bool Update(Task task)
		{
			bool isSuccessful;

			int affectedRows = _taskRepository.Update(task);
			isSuccessful = affectedRows > 0;

			return isSuccessful;
		}

		/// <summary>
		/// <Author>Antonio Bernobić</Author>
		/// </summary>
		public Task GetTaskByProjectIdAndName(int projectId, string name)
		{
			return _taskRepository.GetTaskByProjectIdAndName(projectId, name);
		}

		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		public int AddTask(Task task)
		{
			return _taskRepository.Add(task);
		}


		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		public int RemoveTask(Task task)
		{
			return _taskRepository.Remove(task);
		}

		/// <summary>
		/// <Author>Gabriel Vesel</Author>
		/// </summary>
		public List<Task> GetAllUserTasks(int projectId, int userId)
		{
			return _taskRepository.GetAllUserTasks(projectId, userId).ToList();
		}


		public List<Task> GetTasksByProjectIdAndUserIdAndTaskStatusId(int projectId, int userId, int taskStatusId)
		{
			return _taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId).ToList();
		}

	}
}
