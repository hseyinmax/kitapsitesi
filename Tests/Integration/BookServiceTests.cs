using BLL.Services;
using CORE.Concretes.DTOs;

namespace Tests.Integration;

public class BookServiceTests
{
    // Satranç kitabının bilgileriyle dolu düzenleme formu.
    private static BookEditDto EditForm(TestDatabase db)
    {
        var book = db.GetBook("Satranç");
        return new BookEditDto
        {
            Id = book.Id,
            Title = book.Title,
            Description = book.Description,
            Isbn = book.Isbn,
            PageCount = book.PageCount,
            Price = book.Price,
            Stock = book.Stock,
            LoadedStock = book.Stock,
            AuthorId = book.AuthorId,
            PublisherId = book.PublisherId,
            CategoryId = book.CategoryId
        };
    }

    [Fact]
    public void KitapAdiylaArama()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);

        var books = service.SearchBooks("Satranç", null);

        var book = Assert.Single(books);
        Assert.Equal("Satranç", book.Title);
    }

    [Fact]
    public void YazarAdiylaArama()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);

        var books = service.SearchBooks("Orwell", null);

        Assert.Equal(2, books.Count());
    }

    [Fact]
    public void KategoriyeGoreFiltreleme()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);
        var category = db.Context.Categories.Single(c => c.Name == "Şiir");

        var books = service.SearchBooks(null, category.Id);

        Assert.Equal(2, books.Count());
        Assert.All(books, b => Assert.Equal("Şiir", b.Category.Name));
    }

    [Fact]
    public async Task KitapEklenir()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);
        var form = EditForm(db);
        form.Title = "Yeni Kitap";
        form.Isbn = "978-0-306-40615-7";

        var result = await service.CreateBookAsync(form);

        Assert.True(result.IsSuccess);
        Assert.Equal("9780306406157", db.GetBook("Yeni Kitap").Isbn);
    }

    [Fact]
    public async Task AyniIsbnIleKitapEklenmez()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);
        var form = EditForm(db);
        form.Title = "Yeni Kitap";

        var result = await service.CreateBookAsync(form);

        Assert.False(result.IsSuccess);
        Assert.DoesNotContain(service.GetBooks(), b => b.Title == "Yeni Kitap");
    }

    [Fact]
    public async Task KitapGuncellenir()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);
        var form = EditForm(db);
        form.Price = 40m;

        var result = await service.UpdateBookAsync(form);

        Assert.True(result.IsSuccess);
        Assert.Equal(40m, db.GetBook("Satranç").Price);
    }

    [Fact]
    public async Task StokDegistiyseKitapGuncellenmez()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);
        var form = EditForm(db);
        form.Price = 40m;
        form.LoadedStock = 5;

        var result = await service.UpdateBookAsync(form);

        Assert.False(result.IsSuccess);
        Assert.Equal(35m, db.GetBook("Satranç").Price);
    }

    [Fact]
    public async Task KitapSilinir()
    {
        using var db = new TestDatabase();
        var service = new BookService(db.UnitOfWork);

        var result = await service.DeleteBookAsync(db.GetBook("Satranç").Id);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(service.GetBooks(), b => b.Title == "Satranç");
    }
}
