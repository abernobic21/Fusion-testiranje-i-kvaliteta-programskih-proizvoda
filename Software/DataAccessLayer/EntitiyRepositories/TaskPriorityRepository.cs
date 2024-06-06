using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories {
    public class TaskPriorityRepository : Repository<TaskPriority>, ITaskPriorityRepository {
        public TaskPriorityRepository() : base(new DatabaseModel()) {
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public IQueryable<TaskPriority> GetTaskPriorities() {
            var query = from tp in Entities
                        select tp;
            return query;
        }

        public override int Update(TaskPriority entity) {
            throw new NotImplementedException();
        }
    }
}
