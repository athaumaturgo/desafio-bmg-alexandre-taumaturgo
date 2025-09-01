using BigEcommerce.Application.Features.Auth;
using BigEcommerce.Domain.Entities;
using BigEcommerce.Domain.Enums;
using BigEcommerce.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BigEcommerce.Tests;

public class LoginHandlerTests
{
    private static (AppDbContext db, IConfiguration cfg) Ctx()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("login-" + System.Guid.NewGuid())
            .Options;
        var db = new AppDbContext(opts);
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "p3KJ6u2Ww7NYV1Jx6kKQa9bKqWc4Qm2rP7u4v8s1t2r5y8a9b0c3d6f9g2h5j8"
            })
            .Build();
        return (db, cfg);
    }

    [Fact]
    public async Task ShouldLoginAndReturnTokenAndRole()
    {
        var (db, cfg) = Ctx();
        db.Users.Add(new User { Email = "u@x.com", Password = "p", Role = Role.Customer });
        await db.SaveChangesAsync();

        var h = new LoginHandler(db, cfg);
        var res = await h.Handle(new LoginCommand("u@x.com", "p"), CancellationToken.None);

        Assert.False(string.IsNullOrWhiteSpace(res.Token));
        Assert.Equal(Role.Customer.ToString(), res.Role);
    }

    [Fact]
    public async Task ShouldThrowOnInvalidCredentials()
    {
        var (db, cfg) = Ctx();
        db.Users.Add(new User { Email = "u@x.com", Password = "p", Role = Role.Customer });
        await db.SaveChangesAsync();

        var h = new LoginHandler(db, cfg);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            h.Handle(new LoginCommand("u@x.com", "wrong"), CancellationToken.None));
    }
}