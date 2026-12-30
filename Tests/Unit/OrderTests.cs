using CORE.Concretes.Entities;

namespace Tests.Unit;

public class OrderTests
{
    [Fact]
    public void ToplamButunKitaplariKapsar()
    {
        var order = new Order();
        order.Items.Add(new OrderItem { UnitPrice = 40m, Quantity = 2 });
        order.Items.Add(new OrderItem { UnitPrice = 25m, Quantity = 1 });

        Assert.Equal(105m, order.Total);
    }
}
