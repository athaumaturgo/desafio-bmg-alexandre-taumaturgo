using BigEcommerce.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BigEcommerce.Application.Features.Products;

public sealed record GetProductsQuery() : IRequest<List<ProductDto>>;
public sealed record ProductDto(int Id, string Name, decimal Price, int Stock);

public sealed class GetProductsHandler(AppDbContext db) : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        return await db.Products
            .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock))
            .ToListAsync(ct);
    }
}