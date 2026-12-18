namespace Demo_BLL.DTOs;

public record ProductEditDto(
    Guid? Id,
    string Name,
    string Sku,
    string? Slug,
    Guid? CategoryId,
    string? Description,
    decimal Price,
    string Currency,
    int StockQty,
    string Status);

public record SaveProductRequest(
    Guid? Id,
    string? Name,
    string? Sku,
    string? Slug,
    Guid? CategoryId,
    string? Description,
    decimal Price,
    string? Currency,
    int StockQty,
    string? Status);


