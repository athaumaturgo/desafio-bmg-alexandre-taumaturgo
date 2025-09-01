using BigEcommerce.Domain.Entities;
using BigEcommerce.Infrastructure;
using MediatR;

namespace BigEcommerce.Application.Features.Products;

public sealed class CreateProductHandler(AppDbContext db) : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var p = new Product { Name = request.Name, Price = request.Price, Stock = request.Stock };
        db.Products.Add(p);
        await db.SaveChangesAsync(ct);
        return p.Id;
    }
}