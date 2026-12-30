using BLL.Services;

namespace Tests.Integration;

public class CategoryServiceTests
{
    [Fact]
    public async Task KategoriEklenir()
    {
        using var db = new TestDatabase();
        var service = new CategoryService(db.UnitOfWork);

        var result = await service.CreateCategoryAsync("Tarih");

        Assert.True(result.IsSuccess);
        Assert.Contains(service.GetCategories(), c => c.Name == "Tarih");
    }

    [Fact]
    public async Task AyniIsimdeKategoriEklenmez()
    {
        using var db = new TestDatabase();
        var service = new CategoryService(db.UnitOfWork);

        var result = await service.CreateCategoryAsync("Roman");

        Assert.False(result.IsSuccess);
        Assert.Single(service.GetCategories(), c => c.Name == "Roman");
    }

    [Fact]
    public async Task KitabiOlanKategoriSilinmez()
    {
        using var db = new TestDatabase();
        var service = new CategoryService(db.UnitOfWork);
        var category = service.GetCategories().Single(c => c.Name == "Roman");

        var result = await service.DeleteCategoryAsync(category.Id);

        Assert.False(result.IsSuccess);
        Assert.Contains(service.GetCategories(), c => c.Name == "Roman");
    }

    [Fact]
    public async Task BosKategoriSilinir()
    {
        using var db = new TestDatabase();
        var service = new CategoryService(db.UnitOfWork);
        await service.CreateCategoryAsync("Tarih");
        var category = service.GetCategories().Single(c => c.Name == "Tarih");

        var result = await service.DeleteCategoryAsync(category.Id);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(service.GetCategories(), c => c.Name == "Tarih");
    }
}
