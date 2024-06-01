using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyRepositories
{
    public abstract class Repository<T> : IDisposable where T : class
    {
        protected DatabaseModel Context { get; set; }

        protected DbSet<T> Entities { get; set; }

        protected Repository(DatabaseModel context)
        {
            Context = new DatabaseModel();
            Entities = Context.Set<T>();
        }

        public virtual void Dispose()
        {
            Context.Dispose();   
        }

        public virtual IQueryable<T> GetAll()
        {
            var query = from e in Entities select e;
            return query;
        }

        public virtual int Add(T entity)
        {
            Entities.Add(entity);
            return SaveChanges();
        }

        public abstract int Update(T entity);

        public virtual int Remove(T entity)
        {
            Entities.Attach(entity);
            Entities.Remove(entity);
            return SaveChanges();
        }

        public virtual int SaveChanges()
        {
            return Context.SaveChanges();
        }

    }
}
