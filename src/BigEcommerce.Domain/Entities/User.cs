using BigEcommerce.Domain.Enums;

namespace BigEcommerce.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public Role Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool ValidatePassword(string plain) => Password == plain;
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public void ReserveStock(int quantity)
    {
        if (quantity <= 0) throw new InvalidOperationException("Quantity must be > 0.");
        if (Stock < quantity) throw new InvalidOperationException($"Insufficient stock for product {Name}.");
        Stock -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReleaseStock(int quantity)
    {
        if (quantity <= 0) throw new InvalidOperationException("Quantity must be > 0.");
        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public void AddItem(Product product, int quantity)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));
        if (quantity <= 0) throw new InvalidOperationException("Quantity must be > 0.");
        Items.Add(new OrderItem
        {
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = product.Price
        });
        RecalculateTotal();
    }

    public void RecalculateTotal()
    {
        Total = Items.Sum(i => i.Subtotal);
    }

    public void MarkAsPaid()
    {
        if (Status == OrderStatus.Paid) return;
        if (Items.Count == 0) throw new InvalidOperationException("Order must have at least one item to pay.");
        if (Total <= 0) throw new InvalidOperationException("Order total must be > 0 to pay.");
        Status = OrderStatus.Paid;
        PaidAt = DateTime.UtcNow;
    }
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => UnitPrice * Quantity;
}
