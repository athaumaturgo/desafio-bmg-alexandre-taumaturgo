using MediatR;

namespace BigEcommerce.Application.Features.Products;

public sealed record CreateProductCommand(string Name, decimal Price, int Stock) : IRequest<int>;