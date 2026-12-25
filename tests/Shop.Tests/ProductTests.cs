using Shop.Domain.Catalog;
using Xunit;

namespace Shop.Tests;

public sealed class ProductTests
{
    [Fact]
    public void OnlyAnActiveProductWithEnoughStockCanBeReserved()
    {
        var product = new Product
        {
            Name = "Caneca", Description = "Caneca", Category = "Caneca", Brand = ".NET",
            Image = "/catalog/2.png", Available = 1, Price = 8.50m
        };

        Assert.True(product.CanReserve(1));
        Assert.False(product.CanReserve(2));
        Assert.False(product.CanReserve(0));
        product.Active = false;
        Assert.False(product.CanReserve(1));
    }
    [Theory]
    [InlineData(true, 1, 1, true)]
    [InlineData(true, 1, 2, false)]
    [InlineData(true, 1, 0, false)]
    [InlineData(true, 1, -1, false)]
    [InlineData(true, 0, 1, false)]
    [InlineData(false, 1, 1, false)]
    public void CanReserveChecksStateAndQuantity(bool active, int available, int quantity, bool expected)
    {
        var product = new Product
        {
            Name = "Caneca", Description = "Caneca", Category = "Caneca", Brand = ".NET",
            Image = "/catalog/2.png", Active = active, Available = available, Price = 8.50m
        };

        Assert.Equal(expected, product.CanReserve(quantity));
        Assert.Equal(available, product.Available);
        Assert.Equal(expected, product.CanReserve(quantity));
        Assert.Equal(available, product.Available);
    }
}
