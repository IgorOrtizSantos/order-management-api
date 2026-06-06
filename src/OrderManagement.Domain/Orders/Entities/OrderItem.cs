using OrderManagement.Domain.Common.GuardClauses;

namespace OrderManagement.Domain.Orders.Entities;

public sealed class OrderItem
{
    private OrderItem() { }

    private OrderItem(Guid id, string productName, int quantity, decimal unitPrice)
    {
        Guard.AgainstEmpty(id, "Order item id is required");
        Guard.AgainstNullOrWhiteSpace(productName, "Product name is required");
        Guard.AgainstLessOrEqualZero(quantity, "Quantity must be greater than zero");
        Guard.AgainstLessOrEqualZero(unitPrice, "Unit price must be greater than zero");

        Id = id;
        ProductName = productName.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Total => Quantity * UnitPrice;

    public static OrderItem Create(string productName, int quantity, decimal unitPrice)
        => new(Guid.NewGuid(), productName, quantity, unitPrice);
}
