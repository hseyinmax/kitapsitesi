using CORE.Abstracts.Bases;
using System.Linq.Expressions;

namespace CORE.Utils
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        Task InsertOneAsync(TEntity entity);
        IQueryable<TEntity> Query();
        void DeleteOne(TEntity entity);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression);
    }
}
