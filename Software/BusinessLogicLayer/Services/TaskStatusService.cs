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
                return taskStatusRepository.GetNotStartedStatus().AsEnumerable().FirstOrDefault();
            }
        }


        public TaskStatus GetInProgressStatus()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetInProgressStatus().AsEnumerable().FirstOrDefault();
            }
        }


        public TaskStatus GetWaitingForReviewStatus()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetWaitingForReviewStatus().AsEnumerable().FirstOrDefault();
            }
        }


        public TaskStatus GetFinishedStatus()
        {
            using (var taskStatusRepository = new TaskStatusRepository())
            {
                return taskStatusRepository.GetFinishedStatus().AsEnumerable().FirstOrDefault();
            }
        }

        

    }
}
