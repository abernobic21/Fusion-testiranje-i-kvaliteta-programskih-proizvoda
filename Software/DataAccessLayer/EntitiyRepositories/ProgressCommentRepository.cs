using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories
{

    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class ProgressCommentRepository : Repository<ProgressComment>
    {
        public ProgressCommentRepository() : base(new DatabaseModel())
        {
        }

        public IQueryable<ProgressCommentView> GetAllCommentsByTaskId(int taskId)
        {
            var query = from c in Entities
                        where c.AssigneeTaskId == taskId
                        select new ProgressCommentView
                        {
                            Comment = c.Comment,
                            Date = c.Date,
                            Username = c.Assignee.TeamMember.User.Username
                        };
            return query;
        }

        public override int Update(ProgressComment entity)
        {
            throw new NotImplementedException();
        }
    }
}
