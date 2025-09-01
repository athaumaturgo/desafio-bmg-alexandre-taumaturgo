namespace BigEcommerce.Application.Features.Products;

public sealed record CreateOrderResult(int Id, decimal Total, string Status);