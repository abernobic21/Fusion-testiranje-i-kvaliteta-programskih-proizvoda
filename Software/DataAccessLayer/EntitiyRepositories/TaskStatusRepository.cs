using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace DataAccessLayer.EntitiyRepositories {

    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class TaskStatusRepository : Repository<TaskStatus>, ITaskStatusRepository {
        public TaskStatusRepository() : base(new DatabaseModel()) {
        }

        public override int Update(TaskStatus entity) {
            throw new NotImplementedException();
        }

        public IQueryable<TaskStatus> GetNotStartedStatus() {
            var query = from s in Entities where s.Name == "Nije započet" select s;
            return query;
        }

        public IQueryable<TaskStatus> GetInProgressStatus() {
            var query = from s in Entities where s.Name == "U tijeku" select s;
            return query;
        }

        public IQueryable<TaskStatus> GetWaitingForReviewStatus() {
            var query = from s in Entities where s.Name == "Čeka pregled" select s;
            return query;
        }

        public IQueryable<TaskStatus> GetFinishedStatus() {
            var query = from s in Entities where s.Name == "Završen" select s;
            return query;
        }
    }
}
