using BigEcommerce.Application.Features.Products;
using BigEcommerce.Domain.Entities;

namespace BigEcommerce.Tests;

public class ProductTests
{
    [Fact]
    public void ReserveStock_ShouldThrow_WhenInsufficientStock()
    {
        var product = new Product { Name = "iPhone", Price = 5000m, Stock = 1 };
        Assert.Throws<InvalidOperationException>(() => product.ReserveStock(2));
    }
}