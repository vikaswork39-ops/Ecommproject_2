using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecommproject_2.DataAccess.Repository.IRepository
{
    public interface IRepository<T>where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);
        void Remove(int id);
        void RemoveRang(IEnumerable<T> entities);
        T Get(int id);

        IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> OrderBy = null,
            string includeproperties = null);//category,CoverType

        T FirstOrDefault(Expression<Func<T, bool>> filter = null,
            string includeproperties = null);
    }
}
