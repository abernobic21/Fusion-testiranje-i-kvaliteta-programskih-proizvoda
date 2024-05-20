using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class TaskPriorityService
    {
        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<TaskPriority> GetTaskPriorities()
        {
            using (var taskPriorityRepository = new TaskPriorityRepository())
            {
                return taskPriorityRepository.GetTaskPriorities().ToList();
            }
        }
    }
}
