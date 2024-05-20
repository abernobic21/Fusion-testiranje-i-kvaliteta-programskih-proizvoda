using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace BusinessLogicLayer.Services
{


    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class TaskStatusService
    {

        public List<TaskStatus> GetAll()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetAll().ToList();
            }

        }

        public TaskStatus GetNotStartedStatus()
        {
            using(var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetNotStartedStatus().ToList().FirstOrDefault();
            }
        }


        public TaskStatus GetInProgressStatus()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetInProgressStatus().ToList().FirstOrDefault();
            }
        }


        public TaskStatus GetWaitingForReviewStatus()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetWaitingForReviewStatus().ToList().FirstOrDefault();
            }
        }


        public TaskStatus GetFinishedStatus()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetFinishedStatus().ToList().FirstOrDefault();
            }
        }

        

    }
}
