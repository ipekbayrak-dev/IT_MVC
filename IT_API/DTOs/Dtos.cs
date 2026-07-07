namespace IT_API.DTOs;

// ── Generic API response wrapper ──────────────────────────────────────────────

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public int StatusCode { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message, StatusCode = 200 };

    public static ApiResponse<T> Created(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message, StatusCode = 201 };

    public static ApiResponse<T> Fail(string message, int statusCode = 400) =>
        new() { Success = false, Message = message, StatusCode = statusCode };
}

// ── Auth DTOs ─────────────────────────────────────────────────────────────────

public record RegisterRequest(string Username, string Password, string Role = "User");

public record LoginRequest(string Username, string Password);

public record AuthResponse(string Token, string Username, string Role, DateTime ExpiresAt);

// ── Category DTOs ─────────────────────────────────────────────────────────────

public record CategoryDto(int CategoryId, string CategoryName, string? Description);

// ── Supplier DTOs ─────────────────────────────────────────────────────────────

public record SupplierDto(
    int SupplierId,
    string CompanyName,
    string? ContactName,
    string? ContactTitle,
    string? Country,
    string? City,
    string? Phone);

// ── Product DTOs ──────────────────────────────────────────────────────────────

public record ProductDto(
    int ProductId,
    string ProductName,
    int? CategoryId,
    string? CategoryName,
    int? SupplierId,
    string? SupplierName,
    string? QuantityPerUnit,
    decimal? UnitPrice,
    short? UnitsInStock,
    short? UnitsOnOrder,
    short? ReorderLevel,
    bool Discontinued);

public record CreateProductRequest(
    string ProductName,
    int? CategoryId,
    int? SupplierId,
    string? QuantityPerUnit,
    decimal? UnitPrice,
    short? UnitsInStock,
    short? UnitsOnOrder,
    short? ReorderLevel,
    bool Discontinued = false);

public record UpdateProductRequest(
    string ProductName,
    int? CategoryId,
    int? SupplierId,
    string? QuantityPerUnit,
    decimal? UnitPrice,
    short? UnitsInStock,
    short? UnitsOnOrder,
    short? ReorderLevel,
    bool Discontinued);

// ── Customer DTOs ─────────────────────────────────────────────────────────────

public record CustomerDto(
    string CustomerId,
    string CompanyName,
    string? ContactName,
    string? ContactTitle,
    string? Country,
    string? City,
    string? Phone);

// ── Order DTOs ────────────────────────────────────────────────────────────────

public record OrderDetailDto(
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    short Quantity,
    float Discount,
    decimal LineTotal);

public record OrderDto(
    int OrderId,
    string? CustomerId,
    string? CustomerName,
    int? EmployeeId,
    string? EmployeeName,
    DateTime? OrderDate,
    DateTime? RequiredDate,
    DateTime? ShippedDate,
    decimal? Freight,
    string? ShipCountry,
    string? ShipCity,
    List<OrderDetailDto> Details);

public record OrderSummaryDto(
    int OrderId,
    string? CustomerId,
    string? CustomerName,
    DateTime? OrderDate,
    DateTime? ShippedDate,
    decimal? Freight,
    string? ShipCountry,
    int ItemCount);
