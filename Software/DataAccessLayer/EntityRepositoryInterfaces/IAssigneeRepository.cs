using EntitiesLayer;
using EntitiesLayer.Views;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces {
    public interface IAssigneeRepository {
        int AddAssignees(List<Assignee> assignees);
        IQueryable<Assignee> GetAssignee(int taskId, int userId);
        IQueryable<AssigneeView> GetTaskAssigneesAsViews(int taskId);
        int Update(Assignee entity);
    }
}