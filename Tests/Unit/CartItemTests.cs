using CORE.Concretes.DTOs;
using CORE.Concretes.Entities;

namespace Tests.Unit;

public class CartItemTests
{
    [Fact]
    public void TutarAdetleCarpilir()
    {
        var item = new CartItemDto { Book = new Book { Price = 50m }, Quantity = 3 };

        Assert.Equal(150m, item.TotalPrice);
    }

    [Fact]
    public void TutardaIndirimliFiyatKullanilir()
    {
        var item = new CartItemDto { Book = new Book { Price = 100m, DiscountRate = 20 }, Quantity = 2 };

        Assert.Equal(160m, item.TotalPrice);
    }
}
