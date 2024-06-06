using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;


namespace BusinessLogicLayer.Services
{


    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class TaskStatusService
    {
        private ITaskStatusRepository _taskStatusRepository;

        public TaskStatusService(ITaskStatusRepository taskStatusRepository)
        {
            _taskStatusRepository = taskStatusRepository;
        }
        public List<TaskStatus> GetAll() 
        {
            return _taskStatusRepository.GetAll().ToList();
        }

        public TaskStatus GetNotStartedStatus()
        {
            return _taskStatusRepository.GetNotStartedStatus().AsEnumerable().FirstOrDefault();
        }

        public TaskStatus GetInProgressStatus() 
        {
            return _taskStatusRepository.GetInProgressStatus().AsEnumerable().FirstOrDefault();
        }

        public TaskStatus GetWaitingForReviewStatus() 
        {
            return _taskStatusRepository.GetWaitingForReviewStatus().AsEnumerable().FirstOrDefault();
        }

        public TaskStatus GetFinishedStatus()
        {
            return _taskStatusRepository.GetFinishedStatus().AsEnumerable().FirstOrDefault();
        }
    }
}
