using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services {
    public class AssigneeService
    {
        private IAssigneeRepository _assigneeRepository;

        public AssigneeService(IAssigneeRepository assigneeRepository)
        {
            _assigneeRepository = assigneeRepository;   
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public Assignee GetAssignee(int taskId, int userId) 
        {
            return _assigneeRepository.GetAssignee(taskId, userId).AsEnumerable().FirstOrDefault();
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public List<AssigneeView> GetAssigneesAsViewsByTaskId(int taskId) 
        {
            return _assigneeRepository.GetTaskAssigneesAsViews(taskId).ToList();
        }


        public int AddAssignees(List<Assignee> assignees)
        {
            return _assigneeRepository.AddAssignees(assignees);
        }

    }
}
