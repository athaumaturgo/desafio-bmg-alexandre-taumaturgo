using System.Security.Claims;
using System.Text;
using BigEcommerce.Application.Features.Auth;
using BigEcommerce.Application.Features.Products;
using BigEcommerce.Domain.Entities;
using BigEcommerce.Domain.Enums;
using BigEcommerce.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
 
builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("big-ecommerce"));
 
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<LoginCommand>();
}); 

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(o =>
  {
      o.TokenValidationParameters = new TokenValidationParameters
      {
          ValidateIssuer = false,
          ValidateAudience = false,
          ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"] ?? "dev-secret-key-change-me"))
      };
  });
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

var app = builder.Build();
 
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User { Email = "admin@bmg.com", Password = "admin", Role = Role.Admin },
            new User { Email = "customer@bmg-customer.com", Password = "customer", Role = Role.Customer }
        );
        db.Products.Add(new Product { Name = "iPhone", Price = 1.00m, Stock = 1000 });
        await db.SaveChangesAsync();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();
 
app.MapGet("/", () => "OK");
 
app.MapPost("/auth/login", async (IMediator mediator, LoginCommand req) =>
{
    try
    {
        var res = await mediator.Send(req);
        return Results.Ok(res);
    }
    catch (UnauthorizedAccessException)
    {
        return Results.Unauthorized();
    }
});
 
app.MapPost("/products", async (IMediator mediator, CreateProductCommand req) =>
{
    var id = await mediator.Send(req);
    return Results.Created($"/products/{id}", new { id });
}).RequireAuthorization(p => p.RequireRole(nameof(Role.Admin)));

app.MapGet("/products", async (IMediator mediator) =>
{
    var list = await mediator.Send(new GetProductsQuery());
    return Results.Ok(list);
});
 
app.MapPost("/orders", async (IMediator mediator, CreateOrderHttpRequest body, HttpContext ctx) =>
{
    var uid = int.Parse(ctx.User.FindFirstValue("uid") ?? "0");
    if (uid == 0) return Results.Unauthorized();
    var res = await mediator.Send(new CreateOrderCommand(uid, body.Items));
    return Results.Ok(res);
}).RequireAuthorization();

app.MapPost("/orders/{id:int}/pay", async (IMediator mediator, int id) =>
{
    var res = await mediator.Send(new PayOrderCommand(id));
    return Results.Ok(res);
}).RequireAuthorization();

app.Run();

public sealed record CreateOrderHttpRequest(List<CreateOrderItem> Items);
