using CORE.Abstracts.Bases;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CORE.Utils
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly DbSet<TEntity> set;
        public Repository(DbContext context)
        {
            set = context.Set<TEntity>();
        }

        public async Task InsertOneAsync(TEntity entity)
        {
            await set.AddAsync(entity);
        }

        public IQueryable<TEntity> Query()
        {
            return set;
        }

        public void DeleteOne(TEntity entity)
        {
            set.Remove(entity);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await set.AnyAsync(expression);
        }
    }
}