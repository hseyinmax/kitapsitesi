using BLL.Services;
using CORE.Concretes.DTOs;

namespace Tests.Integration;

public class OrderServiceTests
{
    private static OrderCreateDto Form(decimal total)
    {
        return new OrderCreateDto
        {
            FullName = "Test Müşteri",
            Phone = "0555 000 00 00",
            Address = "Test adresi",
            Total = total
        };
    }

    [Fact]
    public async Task SiparisVerilinceStokAzalir()
    {
        using var db = new TestDatabase();
        var service = new OrderService(db.UnitOfWork);
        var cart = new Dictionary<int, int> { [db.GetBook("Satranç").Id] = 2 };

        var result = await service.CreateOrderAsync("uye1", Form(70m), cart);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, db.GetBook("Satranç").Stock);
    }

    [Fact]
    public async Task UyeYalnizKendiSiparisiniGorur()
    {
        using var db = new TestDatabase();
        var service = new OrderService(db.UnitOfWork);
        var cart = new Dictionary<int, int> { [db.GetBook("Satranç").Id] = 1 };

        await service.CreateOrderAsync("uye1", Form(35m), cart);

        var order = Assert.Single(service.GetOrdersByUser("uye1"));
        Assert.Equal(35m, order.Total);
        Assert.Empty(service.GetOrdersByUser("uye2"));
    }

    [Fact]
    public async Task BosSepetleSiparisVerilmez()
    {
        using var db = new TestDatabase();
        var service = new OrderService(db.UnitOfWork);

        var result = await service.CreateOrderAsync("uye1", Form(0m), new Dictionary<int, int>());

        Assert.False(result.IsSuccess);
        Assert.Empty(service.GetOrders());
    }

    [Fact]
    public async Task StokYetmezseSiparisVerilmez()
    {
        using var db = new TestDatabase();
        var service = new OrderService(db.UnitOfWork);
        var cart = new Dictionary<int, int> { [db.GetBook("Satranç").Id] = 4 };

        var result = await service.CreateOrderAsync("uye1", Form(140m), cart);

        Assert.False(result.IsSuccess);
        Assert.Empty(service.GetOrders());
        Assert.Equal(3, db.GetBook("Satranç").Stock);
    }

    [Fact]
    public async Task FiyatDegistiyseSiparisVerilmez()
    {
        using var db = new TestDatabase();
        var service = new OrderService(db.UnitOfWork);
        var cart = new Dictionary<int, int> { [db.GetBook("Satranç").Id] = 1 };

        var result = await service.CreateOrderAsync("uye1", Form(30m), cart);

        Assert.False(result.IsSuccess);
        Assert.Empty(service.GetOrders());
    }

    [Fact]
    public async Task KitapSilinseDeSiparisKalir()
    {
        using var db = new TestDatabase();
        var orders = new OrderService(db.UnitOfWork);
        var books = new BookService(db.UnitOfWork);
        var bookId = db.GetBook("Satranç").Id;
        await orders.CreateOrderAsync("uye1", Form(35m), new Dictionary<int, int> { [bookId] = 1 });

        await books.DeleteBookAsync(bookId);

        var order = Assert.Single(orders.GetOrdersByUser("uye1"));
        Assert.Equal("Satranç", order.Items.Single().BookTitle);
    }
}
