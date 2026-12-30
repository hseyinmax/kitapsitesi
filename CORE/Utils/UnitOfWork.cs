using CORE.Abstracts.Bases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CORE.Utils
{
    public class UnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
    {
        private readonly TContext context;
        private readonly ILogger<UnitOfWork<TContext>> logger;
        private readonly Dictionary<Type, object> repositories = [];

        public UnitOfWork(TContext context, ILogger<UnitOfWork<TContext>> logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
            if (!repositories.ContainsKey(typeof(TEntity)))
            {
                repositories[typeof(TEntity)] = new Repository<TEntity>(context);
            }

            return (IRepository<TEntity>)repositories[typeof(TEntity)];
        }

        public async Task<Reply> CommitAsync()
        {
            try
            {
                await context.SaveChangesAsync();
                return Reply.Success();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Reply.Fail("Kayıt değişti. Sayfayı yenileyip tekrar deneyin.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Veritabanına kaydedilemedi");
                return Reply.Fail("Kayıt sırasında bir hata oluştu. Lütfen tekrar deneyin.");
            }
        }
    }
}