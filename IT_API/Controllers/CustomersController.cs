using IT_API.Data;
using IT_API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_API.Controllers;

/// <summary>
/// Access to Northwind Customers. Read endpoints require JWT; browsing by country is public.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly NorthwindContext _context;

    public CustomersController(NorthwindContext context)
    {
        _context = context;
    }

    /// <summary>Get all customers (paginated).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 20;

        var total = await _context.Customers.CountAsync();
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.CompanyName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerDto(
                c.CustomerId, c.CompanyName, c.ContactName,
                c.ContactTitle, c.Country, c.City, c.Phone))
            .ToListAsync();

        var paged = new
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize),
            Items = customers
        };

        return Ok(ApiResponse<object>.Ok(paged));
    }

    /// <summary>Get a customer by their 5-char ID, with order history.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        var customer = await _context.Customers
            .Include(c => c.Orders)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == id.ToUpper());

        if (customer is null)
            throw new KeyNotFoundException($"Customer '{id}' was not found.");

        var result = new
        {
            customer.CustomerId,
            customer.CompanyName,
            customer.ContactName,
            customer.ContactTitle,
            customer.Address,
            customer.City,
            customer.Region,
            customer.PostalCode,
            customer.Country,
            customer.Phone,
            customer.Fax,
            OrderCount = customer.Orders.Count,
            RecentOrders = customer.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .Select(o => new { o.OrderId, o.OrderDate, o.ShippedDate, o.Freight })
        };

        return Ok(ApiResponse<object>.Ok(result));
    }

    /// <summary>Get customers filtered by country (public — no auth).</summary>
    [HttpGet("by-country/{country}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<CustomerDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCountry(string country)
    {
        var customers = await _context.Customers
            .Where(c => c.Country != null &&
                        c.Country.ToLower() == country.ToLower())
            .AsNoTracking()
            .Select(c => new CustomerDto(
                c.CustomerId, c.CompanyName, c.ContactName,
                c.ContactTitle, c.Country, c.City, c.Phone))
            .ToListAsync();

        return Ok(ApiResponse<List<CustomerDto>>.Ok(customers));
    }
}
