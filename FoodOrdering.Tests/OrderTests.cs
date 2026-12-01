using FoodOrdering.Domain;
using FoodOrdering.Domain.Entities;
using FoodOrdering.Domain.Enums;
using Xunit;

public class OrderTests
{
    [Fact]
    public void Create_ValidData_ReturnsOrder()
    {
        var order = Order.Create("Test", 100000m);
        Assert.Equal("Test", order.CustomerName);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }
}