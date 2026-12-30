using CORE.Concretes.Entities;
using CORE.Utils;
namespace CORE.Abstracts.IServices
{ 
    public interface IAuthorService
    {
        IEnumerable<Author> GetAuthors();
        Task<Reply> CreateAuthorAsync(string fullName, string? biography);
        Task<Reply> UpdateAuthorAsync(int id, string fullName, string? biography);
        Task<Reply> DeleteAuthorAsync(int id);
    }
}