using BusinessLogicLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
            /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
    public class TaskAuthorizer
    {
        public bool CheckIfUserIsAssignee(int taskId)
        {
            var assigneeSerivce = new AssigneeService();
            int userId = Authenticator.LoggedInUser.Id;
            var assignee = assigneeSerivce.GetAssignee(taskId, userId);

            if (assignee != null)
            {
                return true;
            }
            else { return false; }
        }
    }
}
