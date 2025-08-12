using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Core.Data;

namespace FA.JustBlog.Core.Repository
{
        public abstract class Repository<T> : IRepository<T> where T : class
        {
            protected readonly JustBlogContext Context;
            private readonly DbSet<T> _dbSet;

            protected Repository()
            {
                Context = new JustBlogContext();
                _dbSet = Context.Set<T>();
            }
            public int Add(T entity)
            {
                _dbSet.Add(entity);
                return Context.SaveChanges();
            }

            public bool Delete(T entity)
            {
                _dbSet.Remove(entity);
                return Context.SaveChanges() > 0;
            }

            public T Find(int id)
            {
                return _dbSet.Find(id);
            }

            public IList<T> GetAll()
            {
                return _dbSet.ToList();
            }

            public bool Update(T entity)
            {
                Context.Entry(entity).State = EntityState.Modified;
                return Context.SaveChanges() > 0;
            }

            public async Task<PaginatedList<T>> GetAsync(
                Expression<Func<T, bool>> filter = null,
                Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                string includeProperties = "", int pageIndex = 1, int pageSize = 10)
            {
                IQueryable<T> query = _dbSet;
                if (filter != null)
                {
                    query = query.Where(filter);
                }

                foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }

                if (orderBy != null)
                {
                    query = orderBy(query);
                }

                return await PaginatedList<T>.CreateAsync(query.AsNoTracking(), pageIndex, pageSize);
            }
        }   
}
