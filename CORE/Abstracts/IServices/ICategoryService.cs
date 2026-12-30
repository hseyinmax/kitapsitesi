using CORE.Concretes.Entities;
using CORE.Utils;

namespace CORE.Abstracts.IServices
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetCategories();
        Task<Reply> CreateCategoryAsync(string name);
        Task<Reply> UpdateCategoryAsync(int id, string name);
        Task<Reply> DeleteCategoryAsync(int id);
    }
}