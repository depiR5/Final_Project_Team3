namespace Demo_BLL.DTOs.Customers;

public sealed record OrderSummaryDto(Guid Id, int OrderNumber, string Status, decimal GrandTotal, int ItemsCount, DateTime CreatedAtUtc);

public sealed record OrderItemDto(string ProductName, string Sku, decimal UnitPrice, int Quantity, decimal LineTotal);

/// <summary>Only status and time: staff notes and the staff member's id stay internal.</summary>
public sealed record OrderStatusEntryDto(string Status, DateTime ChangedAtUtc);

public sealed record OrderDetailsDto(
    Guid Id,
    int OrderNumber,
    string Status,
    string PaymentMethod,
    string PaymentStatus,
    decimal Subtotal,
    decimal DiscountTotal,
    decimal ShippingTotal,
    decimal GrandTotal,
    string CustomerName,
    string CustomerPhone,
    string? CustomerEmail,
    string ShipCity,
    string? ShipArea,
    string ShipAddressLine,
    string? Notes,
    DateTime CreatedAtUtc,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<OrderStatusEntryDto> History);
