using CORE.Abstracts.IServices;
using CORE.Concretes.DTOs;
using CORE.Concretes.Entities;
using CORE.Utils;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<Book> GetBooks()
        {
            var repo = unitOfWork.GetRepository<Book>();
            return repo.Query()
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .ToList();
        }

        public IEnumerable<Book> SearchBooks(string? search, int? categoryId)
        {
            // Türkçe harfler için karşılaştırmayı SQLite yerine C# tarafında yapıyoruz.
            var books = GetBooks();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                books = books.Where(b =>
                    b.Title.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                    b.Author.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase));
            }

            if (categoryId != null)
                books = books.Where(b => b.CategoryId == categoryId);

            return books.ToList();
        }

        public async Task<Book?> GetBookAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Book>();
            return await repo.Query()
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Reply> CreateBookAsync(BookCreateDto dto)
        {
            var repo = unitOfWork.GetRepository<Book>();
            var isbn = IsbnAttribute.Normalize(dto.Isbn);
            if (await repo.AnyAsync(b => b.Isbn == isbn))
            {
                return Reply.Fail("Bu ISBN ile kayıtlı bir kitap var.");
            }

            var book = new Book();
            Fill(book, dto);
            await repo.InsertOneAsync(book);
            return await unitOfWork.CommitAsync();
        }

        public async Task<Reply> UpdateBookAsync(BookEditDto dto)
        {
            var repo = unitOfWork.GetRepository<Book>();
            var book = await repo.Query().FirstOrDefaultAsync(b => b.Id == dto.Id);
            if (book == null)
            {
                return Reply.Fail("Kitap bulunamadı.");
            }
            if (book.Stock != dto.LoadedStock)
            {
                return Reply.Fail($"Siz düzenlerken stok değişti. Şu an {book.Stock} adet var. Sayfayı yenileyin.");
            }

            var isbn = IsbnAttribute.Normalize(dto.Isbn);
            if (await repo.AnyAsync(b => b.Isbn == isbn && b.Id != dto.Id))
            {
                return Reply.Fail("Bu ISBN ile kayıtlı bir kitap var.");
            }

            Fill(book, dto);
            book.UpdatedAt = DateTime.Now;
            return await unitOfWork.CommitAsync();
        }

        private static void Fill(Book book, BookCreateDto dto)
        {
            book.Title = dto.Title;
            book.Description = dto.Description;
            book.Isbn = IsbnAttribute.Normalize(dto.Isbn);
            book.CoverImageUrl = dto.CoverImageUrl;
            book.PageCount = dto.PageCount;
            book.Price = dto.Price;
            book.DiscountRate = dto.DiscountRate;
            book.Stock = dto.Stock;
            book.AuthorId = dto.AuthorId;
            book.PublisherId = dto.PublisherId;
            book.CategoryId = dto.CategoryId;
        }

        public async Task<Reply> DeleteBookAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Book>();
            var book = await repo.Query().FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
            {
                return Reply.Fail("Kitap bulunamadı.");
            }

            repo.DeleteOne(book);
            return await unitOfWork.CommitAsync();
        }
    }
}