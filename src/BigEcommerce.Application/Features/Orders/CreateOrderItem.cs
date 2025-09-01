using BigEcommerce.Domain.Entities;
using BigEcommerce.Domain.Enums;
using BigEcommerce.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BigEcommerce.Application.Features.Products;

public sealed record CreateOrderItem(int ProductId, int Quantity);

public sealed record CreateOrderCommand(int UserId, List<CreateOrderItem> Items) : IRequest<CreateOrderResult>;

public sealed record CreateOrderResult(int Id, decimal Total, string Status);

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{
    private readonly AppDbContext _db;
    public CreateOrderCommandHandler(AppDbContext db) => _db = db;

    public async Task<CreateOrderResult> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new InvalidOperationException("Order must have at least one item.");

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var prod))
                throw new InvalidOperationException($"Product {item.ProductId} not found.");

            if (item.Quantity <= 0)
                throw new InvalidOperationException("Quantity must be > 0.");

            if (prod.Stock < item.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {prod.Name}.");
        }

        var order = new Order
        {
            UserId = request.UserId,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal total = 0m;
        foreach (var item in request.Items)
        {
            var prod = products[item.ProductId];
            prod.Stock -= item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = prod.Id,
                Quantity = item.Quantity,
                UnitPrice = prod.Price
            });

            total += prod.Price * item.Quantity;
        }

        order.Total = total;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        return new CreateOrderResult(order.Id, order.Total, order.Status.ToString());
    }
}
