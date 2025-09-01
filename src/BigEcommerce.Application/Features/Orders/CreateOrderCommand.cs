using MediatR;

namespace BigEcommerce.Application.Features.Products;

public sealed record CreateOrderCommand(int UserId, List<CreateOrderItem> Items) : IRequest<CreateOrderResult>;