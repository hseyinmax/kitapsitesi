using CORE.Concretes.Entities;
using CORE.Utils;
using DAL;
using DAL.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests.Integration;

// Bellekte çalışır, her test örnek kitaplarla dolu yeni bir veritabanı açar.
public class TestDatabase : IDisposable
{
    private readonly SqliteConnection connection = new("data source=:memory:");

    public BookstoreContext Context { get; }
    public IUnitOfWork UnitOfWork { get; }

    public TestDatabase()
    {
        connection.Open();
        var options = new DbContextOptionsBuilder<BookstoreContext>().UseSqlite(connection).Options;
        Context = new BookstoreContext(options);
        Context.Database.EnsureCreated();
        SeedData.AddTo(Context);
        Context.Users.Add(new IdentityUser { Id = "uye1", UserName = "uye1" });
        Context.SaveChanges();

        UnitOfWork = new UnitOfWork<BookstoreContext>(Context, NullLogger<UnitOfWork<BookstoreContext>>.Instance);
    }

    // AsNoTracking bellekteki nesneyi değil, kaydedilmiş değeri getirir.
    public Book GetBook(string title)
    {
        return Context.Books.AsNoTracking().Single(b => b.Title == title);
    }

    public void Dispose()
    {
        Context.Dispose();
        connection.Dispose();
    }
}
