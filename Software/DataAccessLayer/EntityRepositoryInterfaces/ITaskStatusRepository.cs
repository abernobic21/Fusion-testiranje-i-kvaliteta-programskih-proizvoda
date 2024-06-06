using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces {
    public interface ITaskStatusRepository {
        IQueryable<TaskStatus> GetAll();
        IQueryable<TaskStatus> GetFinishedStatus();
        IQueryable<TaskStatus> GetInProgressStatus();
        IQueryable<TaskStatus> GetNotStartedStatus();
        IQueryable<TaskStatus> GetWaitingForReviewStatus();
        int Update(TaskStatus entity);
    }
}