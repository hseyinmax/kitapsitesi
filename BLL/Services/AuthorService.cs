using CORE.Abstracts.IServices;
using CORE.Concretes.Entities;
using CORE.Utils;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IUnitOfWork unitOfWork;
        public AuthorService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<Author> GetAuthors()
        {
            var repo = unitOfWork.GetRepository<Author>();
            return repo.Query().OrderBy(a => a.FullName).ToList();
        }

        public async Task<Reply> CreateAuthorAsync(string fullName, string? biography)
        {
            var repo = unitOfWork.GetRepository<Author>();
            if (await repo.AnyAsync(a => a.FullName == fullName))
            {
                return Reply.Fail("Bu isimde bir yazar zaten var.");
            }

            var author = new Author { FullName = fullName, Biography = biography };
            await repo.InsertOneAsync(author);
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> UpdateAuthorAsync(int id, string fullName, string? biography)
        {
            var repo = unitOfWork.GetRepository<Author>();
            var author = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (author == null)
            {
                return Reply.Fail("Yazar bulunamadı.");
            }
            if (await repo.AnyAsync(x => x.FullName == fullName && x.Id != id))
            {
                return Reply.Fail("Bu isimde bir yazar zaten var.");
            }
            author.FullName = fullName;
            author.Biography = biography;
            author.UpdatedAt = DateTime.Now;
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> DeleteAuthorAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Author>();
            var author = await repo.Query().FirstOrDefaultAsync(a => a.Id == id);
            if (author == null)
            {
                return Reply.Fail("Yazar bulunamadı.");
            }

            var bookRepo = unitOfWork.GetRepository<Book>();
            if (await bookRepo.AnyAsync(b => b.AuthorId == id))
            {
                return Reply.Fail("Bu yazarın hâlâ kitapları var. Önce kitapların yazarını değiştirin.");
            }
            repo.DeleteOne(author);
            return await unitOfWork.CommitAsync();
        }
    }
}