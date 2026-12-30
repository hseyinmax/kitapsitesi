using CORE.Abstracts.IServices;
using CORE.Concretes.Entities;
using CORE.Utils;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork unitOfWork;
        public CategoryService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<Category> GetCategories()
        {
            var repo = unitOfWork.GetRepository<Category>();
            return repo.Query().OrderBy(c => c.Name).ToList();
        }

        public async Task<Reply> CreateCategoryAsync(string name)
        {
            var repo = unitOfWork.GetRepository<Category>();
            if (await repo.AnyAsync(c => c.Name == name))
            {
                return Reply.Fail("Bu isimde bir kategori zaten var.");
            }
            var category = new Category { Name = name };
            await repo.InsertOneAsync(category);
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> UpdateCategoryAsync(int id, string name)
        {
            var repo = unitOfWork.GetRepository<Category>();
            var category = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (category == null)
            {
                return Reply.Fail("Kategori bulunamadı.");
            }
            if (await repo.AnyAsync(x => x.Name == name && x.Id != id))
            {
                return Reply.Fail("Bu isimde bir kategori zaten var.");
            }
            category.Name = name;
            category.UpdatedAt = DateTime.Now;
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> DeleteCategoryAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Category>();
            var category = await repo.Query().FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return Reply.Fail("Kategori bulunamadı.");
            }
            var bookRepo = unitOfWork.GetRepository<Book>();
            if (await bookRepo.AnyAsync(b => b.CategoryId == id))
            {
                return Reply.Fail("Önce bu kategorideki kitapları başka bir kategoriye taşıyın.");
            }
            repo.DeleteOne(category);
            return await unitOfWork.CommitAsync();
        }
    }
}