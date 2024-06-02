using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace DataAccessLayer.EntitiyRepositories
{
    public class TaskRepository : Repository<Task>
    {
        public TaskRepository() : base(new DatabaseModel())
        {
        }

        public override int Update(Task entity)
        {
            var task = Entities.SingleOrDefault(t => t.Id == entity.Id);
            if (task != null) {
                task.TaskStatusId = entity.TaskStatusId;
                task.Deadline = entity.Deadline;
                task.Description = entity.Description;
                task.Expenses = entity.Expenses;
                task.FinishTime = entity.FinishTime;
                task.Name = entity.Name;
                task.TaskPriorityId = entity.TaskPriorityId;
                task.StartTime = entity.StartTime;
            }
            return SaveChanges();
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<Task> GetTasksByProjectId(int projectId)
        {
            var query = from t in Entities.Include("TaskStatus").Include("TaskPriority").Include("Assignees.TeamMember.User")
                        where t.ProjectId == projectId
                        select t;
            return query;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public int GetTasksCountByProjectIdAndStatus(int projectId, int statusId) {
            var query = (from t in Entities.Include("TaskStatus")
                         where t.ProjectId == projectId && t.TaskStatus.Id == statusId
                         select t).Count();
            return query;
        }
        public IQueryable<Task> GetAllUserTasks(int projectId, int userId)
        {
            var query = from t in Entities.Include("TaskStatus").Include("TaskPriority")
                        where t.ProjectId == projectId && t.Assignees.Any(a => a.TeamMemberUserId == userId)
                        select t;
            return query;
        }

        public int GetProjectTasksCountByStatus(int projectId, int statusId) {
            var query = (from t in Entities.Include("TaskStatus")
                        where t.ProjectId == projectId && t.TaskStatusId== statusId
                        select t).Count();
            return query;
        }

        public IQueryable<Task> GetTasksByProjectIdAndTaskStatusId(int projectId, int taskStatusId)
        {
            var query = from t in Entities.Include("TaskStatus").Include("TaskPriority")
                        where t.ProjectId == projectId && t.TaskStatusId == taskStatusId
                        select t;
            return query;
        }

		public IQueryable<Task> GetTasksByProjectIdAndUserIdAndTaskStatusId(int projectId, int userId, int taskStatusId)
        {
			var query = from t in Entities.Include("TaskStatus").Include("TaskPriority")
						where t.ProjectId == projectId && t.Assignees.Any(a => a.TeamMemberUserId == userId) && t.TaskStatusId == taskStatusId
						select t;
			return query;
		}

		public IQueryable<Task> GetTasksWithExpensesByProjectId(int projectId) {
            var query = from t in Entities
                        where t.FinishTime != null && t.ProjectId == projectId && t.Expenses > 0
                        orderby t.FinishTime ascending
                        select t;
            return query;
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public decimal GetTaskExpensesSumByProjectId(int projectId)
        {
            var sum = (from t in Entities
                        where t.FinishTime != null && t.ProjectId == projectId && t.Expenses > 0
                        select t.Expenses).Sum();

            if(sum == null) return 0;

            return sum.Value;
        }

        /// <summary>
        /// <Author>Antonio Bernobič</Author>
        /// </summary>
        public Task GetTaskByProjectIdAndName(int projectId, string name) {
            var query = from t in Entities
                        where t.ProjectId == projectId && t.Name == name
                        select t;

            return query.FirstOrDefault();
        }


        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public override int Add(Task entity)
        {
            var taskStatus = Context.TaskStatuses.SingleOrDefault(s => s.Id == entity.TaskStatusId);
            var taskPriorty = Context.TaskPriorities.SingleOrDefault(p => p.Id == entity.TaskPriorityId);
            var project = Context.Projects.SingleOrDefault(p => p.Id == entity.ProjectId);
            var task = new Task
            {
                Name = entity.Name,
                Description = entity.Description,
                Deadline = entity.Deadline,
                TaskStatus = taskStatus,
                TaskPriority = taskPriorty,
                Project= project
            };

            foreach (var assignee in entity.Assignees)
            {
                var teamMemmber = Context.TeamMembers.SingleOrDefault(m => m.UserId == assignee.TeamMemberUserId && m.ProjectId==assignee.TeamMemberProjectId);

                var assigneeToAdd = new Assignee
                {
                    TeamMember = teamMemmber,
                };

                task.Assignees.Add(assigneeToAdd);
            }

            Entities.Add(task);
            return SaveChanges();

        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public override int Remove(Task entity)
        {
            Task taskToDelete = Entities.SingleOrDefault(t => t.Id == entity.Id);
            List<ProgressComment> commentsToRemove = new List<ProgressComment>();
            
            if(taskToDelete != null)
            {
                foreach (var assignee in taskToDelete.Assignees)
                {
                    foreach (var comment in assignee.ProgressComments)
                    {
                        commentsToRemove.Add(comment);
                    }
                }

                Context.ProgressComments.RemoveRange(commentsToRemove);
                Context.Assignees.RemoveRange(taskToDelete.Assignees);
                Entities.Attach(taskToDelete);
                Entities.Remove(taskToDelete);
                return SaveChanges();
            }

            return 0;
        }
    }
}
