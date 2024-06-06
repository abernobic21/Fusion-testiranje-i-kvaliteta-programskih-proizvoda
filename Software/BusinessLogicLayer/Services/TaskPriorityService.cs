using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using iText.Bouncycastle.Crypto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class TaskPriorityService
    {
        private ITaskPriorityRepository _taskPriorityRepository;

        public TaskPriorityService(ITaskPriorityRepository taskPriorityRepository)
        {
            _taskPriorityRepository = taskPriorityRepository;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<TaskPriority> GetTaskPriorities() 
        {
            return _taskPriorityRepository.GetTaskPriorities().ToList();
        }
    }
}
