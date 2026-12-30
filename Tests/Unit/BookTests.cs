using CORE.Concretes.Entities;

namespace Tests.Unit;

public class BookTests
{
    [Fact]
    public void IndirimYoksaFiyatDegismez()
    {
        var book = new Book { Price = 100m, DiscountRate = 0 };

        Assert.Equal(100m, book.DiscountedPrice);
    }

    [Fact]
    public void IndirimFiyattanDusulur()
    {
        var book = new Book { Price = 100m, DiscountRate = 10 };

        Assert.Equal(90m, book.DiscountedPrice);
    }

    [Fact]
    public void IndirimliFiyatKurusaYuvarlanir()
    {
        var book = new Book { Price = 19.99m, DiscountRate = 15 };

        Assert.Equal(16.99m, book.DiscountedPrice);
    }
}
