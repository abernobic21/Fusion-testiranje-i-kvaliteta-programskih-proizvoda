using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces {
    public interface ITaskPriorityRepository {
        IQueryable<TaskPriority> GetTaskPriorities();
        int Update(TaskPriority entity);
    }
}