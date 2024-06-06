using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories {

    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class ProjectRoleRepository : Repository<ProjectRole>, IProjectRoleRepository {
        public ProjectRoleRepository() : base(new DatabaseModel()) {
        }

        public IQueryable<ProjectRole> GetProjectLeaderRole() {
            var query = from e in Entities
                        where (e.Name == "Voditelj")
                        select e;
            return query;
        }

        public IQueryable<ProjectRole> GetProjectMemberRole() {
            var query = from e in Entities
                        where (e.Name == "Član")
                        select e;
            return query;
        }

        public IQueryable<ProjectRole> GetProjectRole(int projectRoleId) {
            var query = from e in Entities
                        where (e.Id == projectRoleId)
                        select e;
            return query;
        }

        public override int Update(ProjectRole entity) {
            throw new NotImplementedException();
        }
    }
}
