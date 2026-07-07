using IT_API.Data;
using IT_API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_API.Controllers;

/// <summary>
/// Read-only access to Northwind Categories.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly NorthwindContext _context;

    public CategoriesController(NorthwindContext context)
    {
        _context = context;
    }

    /// <summary>Get all categories.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(c => new CategoryDto(c.CategoryId, c.CategoryName, c.Description))
            .ToListAsync();

        return Ok(ApiResponse<List<CategoryDto>>.Ok(categories));
    }

    /// <summary>Get a category by ID, including its products.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category is null)
            throw new KeyNotFoundException($"Category with ID {id} was not found.");

        var result = new
        {
            category.CategoryId,
            category.CategoryName,
            category.Description,
            Products = category.Products.Select(p => new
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
}
