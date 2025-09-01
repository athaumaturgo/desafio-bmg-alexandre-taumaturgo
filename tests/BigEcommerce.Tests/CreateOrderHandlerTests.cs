using BigEcommerce.Application.Features.Products;
using BigEcommerce.Domain.Entities;
using BigEcommerce.Domain.Enums;
using BigEcommerce.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BigEcommerce.Tests;

public class CreateOrderHandlerTests
{
    [Fact]
    public async Task CreateOrder_DecrementsStock_And_BlocksOversell()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("oversell")
            .Options;
        await using var db = new AppDbContext(opts);

        var prod = new Product { Name = "iPhone", Price = 5000m, Stock = 2 };
        db.Products.Add(prod);
        db.Users.Add(new User { Email = "c@x.com", Password = "p", Role = Role.Customer });
        await db.SaveChangesAsync();

        var h = new CreateOrderCommandHandler(db);

        var ok = await h.Handle(new CreateOrderCommand(
            1, [new(prod.Id, 2)]), CancellationToken.None);

        Assert.Equal(0, (await db.Products.FindAsync(prod.Id))!.Stock);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            h.Handle(new CreateOrderCommand(
                1, [new(prod.Id, 1)]), CancellationToken.None));
    }
}