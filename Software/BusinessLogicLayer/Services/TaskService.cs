using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;



namespace BusinessLogicLayer.Services
{
    public class TaskService
    {

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<Task> GetTasksByProjectId(int projectId)
        {
            using (var taskRepository = new TaskRepository())
            {
                return taskRepository.GetTasksByProjectId(projectId).ToList();
            }
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<Task> GetTasksByProjectIdAndTaskStatusId(int projectId,int taskStatusId)
        {
            using (var taskRepository = new TaskRepository())
            {
                return taskRepository.GetTasksByProjectIdAndTaskStatusId(projectId, taskStatusId).ToList();
            }
        }

        public int GetTasksCountByProjectIdAndStatus(int projectId, int taskStatusId) {
            using (var taskRepository = new TaskRepository()) {
                return taskRepository.GetTasksCountByProjectIdAndStatus(projectId,taskStatusId);
            }
        }
        public List<Task> GetTasksWithExpensesByProjectId(int projectId) {
            using (var taskRepository = new TaskRepository()) {
                return taskRepository.GetTasksWithExpensesByProjectId(projectId).ToList();
            }
        }



		/// <summary>
		/// <Author>Nino Lončar</Author>
		/// </summary>
		public decimal GetTaskExpensesSumByProjectId(int projectId)
        {
            using (var taskRepository = new TaskRepository())
            {
                return taskRepository.GetTaskExpensesSumByProjectId(projectId);
            }
        }

        public bool Update(Task task)
        { 

            bool isSuccessful;

            using (var taskRepository = new TaskRepository())
            {
                int affectedRows = taskRepository.Update(task);
                isSuccessful = affectedRows > 0;

            }

            return isSuccessful;
        }

        /// <summary>
        /// <Author>Antonio Bernobić</Author>
        /// </summary>
        public Task GetTaskByProjectIdAndName(int projectId, string name) {
            using (var taskRepository = new TaskRepository()) {
                return taskRepository.GetTaskByProjectIdAndName(projectId, name);
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AddTask(Task task)
        {
            using (var taskRepository = new TaskRepository())
            {
                return taskRepository.Add(task);
            }
        }


        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public void RemoveTask(Task task)
        {
            using (var taskRepository = new TaskRepository())
            {
                taskRepository.Remove(task);
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<Task> GetAllUserTasks(int projectId, int userId)
        {
            using (var taskRepository = new TaskRepository())
            {
                return taskRepository.GetAllUserTasks(projectId, userId).ToList();
            }
        }


		public List<Task> GetTasksByProjectIdAndUserIdAndTaskStatusId (int projectId, int userId, int taskStatusId)
        {
			using (var taskRepository = new TaskRepository())
			{
				return taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId).ToList();
			}
		}

	}
}
