using IT_API.Data;
using IT_API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_API.Controllers;

/// <summary>
/// Read-only access to Northwind Suppliers and their products.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SuppliersController : ControllerBase
{
    private readonly NorthwindContext _context;

    public SuppliersController(NorthwindContext context)
    {
        _context = context;
    }

    /// <summary>Get all suppliers.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<SupplierDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _context.Suppliers
            .AsNoTracking()
            .Select(s => new SupplierDto(
                s.SupplierId, s.CompanyName, s.ContactName,
                s.ContactTitle, s.Country, s.City, s.Phone))
            .ToListAsync();

        return Ok(ApiResponse<List<SupplierDto>>.Ok(suppliers));
    }

    /// <summary>Get a supplier by ID with their product catalog.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Products)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SupplierId == id);

        if (supplier is null)
            throw new KeyNotFoundException($"Supplier with ID {id} was not found.");

        var result = new
        {
            supplier.SupplierId,
            supplier.CompanyName,
            supplier.ContactName,
            supplier.ContactTitle,
            supplier.Address,
            supplier.City,
            supplier.Region,
            supplier.PostalCode,
            supplier.Country,
            supplier.Phone,
            supplier.Fax,
            Products = supplier.Products.Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.UnitPrice,
                p.UnitsInStock,
                p.Discontinued
            })
        };

        return Ok(ApiResponse<object>.Ok(result));
    }

    /// <summary>Get suppliers grouped by country.</summary>
    [HttpGet("by-country")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGroupedByCountry()
    {
        var grouped = await _context.Suppliers
            .AsNoTracking()
            .GroupBy(s => s.Country)
            .Select(g => new
            {
                Country = g.Key,
                Count = g.Count(),
                Suppliers = g.Select(s => new { s.SupplierId, s.CompanyName, s.City })
            })
            .ToListAsync();

        return Ok(ApiResponse<object>.Ok(grouped));
    }
}
