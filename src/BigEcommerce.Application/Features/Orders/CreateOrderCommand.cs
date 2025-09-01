using BigEcommerce.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BigEcommerce.Application.Features.Products;

public sealed record CreateOrderCommand(int UserId, List<CreateOrderItem> Items) : IRequest<CreateOrderResult>;

public sealed record PayOrderCommand(int OrderId) : IRequest<PayOrderResult>;

public sealed record PayOrderResult(int Id, string Status, DateTime? PaidAt);

public sealed class PayOrderCommandHandler : IRequestHandler<PayOrderCommand, PayOrderResult>
{
    private readonly AppDbContext _db;

    public PayOrderCommandHandler(AppDbContext db) => _db = db;

    public async Task<PayOrderResult> Handle(PayOrderCommand request, CancellationToken ct)
    {
        var order = await _db.Orders.Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);

        if (order is null) throw new InvalidOperationException("Order not found.");

        order.MarkAsPaid();
        await _db.SaveChangesAsync(ct);

        return new PayOrderResult(order.Id, order.Status.ToString(), order.PaidAt);
    }
}