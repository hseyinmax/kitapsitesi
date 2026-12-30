using CORE.Concretes.DTOs;
using CORE.Concretes.Entities;
using CORE.Utils;

namespace CORE.Abstracts.IServices
{
    public interface IBookService
    {
        IEnumerable<Book> GetBooks();
        IEnumerable<Book> SearchBooks(string? search, int? categoryId);
        Task<Book?> GetBookAsync(int id);
        Task<Reply> CreateBookAsync(BookCreateDto dto);
        Task<Reply> UpdateBookAsync(BookEditDto dto);
        Task<Reply> DeleteBookAsync(int id);
    }
}