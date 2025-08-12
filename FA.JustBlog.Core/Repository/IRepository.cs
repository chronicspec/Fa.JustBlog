using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace FA.JustBlog.Core.Repository
{
    public interface IRepository<T>
    {
        T Find(int id);
        int Add(T entity);
        bool Update(T entity);
        bool Delete(T entity);
        IList<T> GetAll();

        Task<PaginatedList<T>> GetAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "", int pageIndex = 1, int pageSize = 10);
    }

}