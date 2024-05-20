using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories
{
    public class AssigneeRepository : Repository<Assignee>
    {
        public AssigneeRepository() : base(new DatabaseModel())
        {
        }

        public override int Update(Assignee entity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<Assignee> GetAssignee(int taskId, int userId)
        {
            var query = from a in Entities where a.TaskId == taskId && a.TeamMemberUserId == userId select a;
            return query;
        }
        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<AssigneeView> GetTaskAssigneesAsViews(int taskId)
        {
            var query = from a in Entities
                        where a.TaskId == taskId
                        orderby a.TeamMember.ProjectRole.Name descending
                        select new AssigneeView
                        {
                            Username = a.TeamMember.User.Username,
                            ProjectRole = a.TeamMember.ProjectRole.Name
                        };
            return query;
        }


        public int AddAssignees(List<Assignee> assignees)
        {
            foreach (Assignee assignee in assignees)
            {
                Entities.Add(assignee);
            }
            return SaveChanges();
        }
    }
}
