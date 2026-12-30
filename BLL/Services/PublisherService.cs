using CORE.Abstracts.IServices;
using CORE.Concretes.Entities;
using CORE.Utils;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IUnitOfWork unitOfWork;
        public PublisherService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<Publisher> GetPublishers()
        {
            var repo = unitOfWork.GetRepository<Publisher>();
            return repo.Query().OrderBy(p => p.Name).ToList();
        }

        public async Task<Reply> CreatePublisherAsync(string name)
        {
            var repo = unitOfWork.GetRepository<Publisher>();
            if (await repo.AnyAsync(p => p.Name == name))
            {
                return Reply.Fail("Bu isimde bir yayınevi zaten var.");
            }
            var publisher = new Publisher { Name = name };
            await repo.InsertOneAsync(publisher);
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> UpdatePublisherAsync(int id, string name)
        {
            var repo = unitOfWork.GetRepository<Publisher>();
            var publisher = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (publisher == null)
            {
                return Reply.Fail("Yayınevi bulunamadı.");
            }
            if (await repo.AnyAsync(x => x.Name == name && x.Id != id))
            {
                return Reply.Fail("Bu isimde bir yayınevi zaten var.");
            }
            publisher.Name = name;
            publisher.UpdatedAt = DateTime.Now;
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> DeletePublisherAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Publisher>();
            var publisher = await repo.Query().FirstOrDefaultAsync(p => p.Id == id);
            if (publisher == null)
            {
                return Reply.Fail("Yayınevi bulunamadı.");
            }
            var bookRepo = unitOfWork.GetRepository<Book>();
            if (await bookRepo.AnyAsync(b => b.PublisherId == id))
            {
                return Reply.Fail("Bu yayınevinin kitapları var. Önce kitapları başka bir yayınevine aktarın.");
            }
            repo.DeleteOne(publisher);
            return await unitOfWork.CommitAsync();
        }
    }
}