using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class AssigneeService
    {
        public int AddAssignees(List<Assignee> assignees)
        {
            using (var assigneeRepository = new AssigneeRepository())
            {
                return assigneeRepository.AddAssignees(assignees);
            }
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public Assignee GetAssignee(int taskId, int userId)
        {
            using (var assigneeRepository = new AssigneeRepository())
            {
                return assigneeRepository.GetAssignee(taskId, userId).AsEnumerable().FirstOrDefault();
            }
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<AssigneeView> GetAssigneesAsViewsByTaskId(int taskId)
        {
            using (var assigneeRepository = new AssigneeRepository())
            {
                return assigneeRepository.GetTaskAssigneesAsViews(taskId).ToList();
            }
        }

    }
}
