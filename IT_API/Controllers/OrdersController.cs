using IT_API.Data;
using IT_API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_API.Controllers;

/// <summary>
/// Read access to Northwind Orders. All endpoints require JWT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly NorthwindContext _context;

    public OrdersController(NorthwindContext context)
    {
        _context = context;
    }

    /// <summary>Get paginated order summaries.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 20;

        var total = await _context.Orders.CountAsync();

        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderSummaryDto(
                o.OrderId,
                o.CustomerId,
                o.Customer != null ? o.Customer.CompanyName : null,
                o.OrderDate,
                o.ShippedDate,
                o.Freight,
                o.ShipCountry,
                o.OrderDetails.Count))
            .ToListAsync();

        var paged = new
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize),
            Items = orders
        };

        return Ok(ApiResponse<object>.Ok(paged));
    }

    /// <summary>Get full order detail by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order is null)
            throw new KeyNotFoundException($"Order {id} was not found.");

        var dto = new OrderDto(
            order.OrderId,
            order.CustomerId,
            order.Customer?.CompanyName,
            order.EmployeeId,
            order.Employee is not null
                ? $"{order.Employee.FirstName} {order.Employee.LastName}"
                : null,
            order.OrderDate,
            order.RequiredDate,
            order.ShippedDate,
            order.Freight,
            order.ShipCountry,
            order.ShipCity,
            order.OrderDetails.Select(od => new OrderDetailDto(
                od.ProductId,
                od.Product.ProductName,
                od.UnitPrice,
                od.Quantity,
                od.Discount,
                Math.Round((decimal)(od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount)), 2)
            )).ToList());

        return Ok(ApiResponse<OrderDto>.Ok(dto));
    }

    /// <summary>Get all orders for a specific customer.</summary>
    [HttpGet("by-customer/{customerId}")]
    [ProducesResponseType(typeof(ApiResponse<List<OrderSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCustomer(string customerId)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .Where(o => o.CustomerId == customerId.ToUpper())
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new OrderSummaryDto(
                o.OrderId,
                o.CustomerId,
                o.Customer != null ? o.Customer.CompanyName : null,
                o.OrderDate,
                o.ShippedDate,
                o.Freight,
                o.ShipCountry,
                o.OrderDetails.Count))
            .ToListAsync();

        return Ok(ApiResponse<List<OrderSummaryDto>>.Ok(orders));
    }

    /// <summary>Get orders placed within a date range.</summary>
    [HttpGet("by-date")]
    [ProducesResponseType(typeof(ApiResponse<List<OrderSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        if (from > to)
            throw new ArgumentException("'from' date must be earlier than 'to' date.");

        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .Where(o => o.OrderDate >= from && o.OrderDate <= to)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new OrderSummaryDto(
                o.OrderId,
                o.CustomerId,
                o.Customer != null ? o.Customer.CompanyName : null,
                o.OrderDate,
                o.ShippedDate,
                o.Freight,
                o.ShipCountry,
                o.OrderDetails.Count))
            .ToListAsync();

        return Ok(ApiResponse<List<OrderSummaryDto>>.Ok(orders));
    }
}
