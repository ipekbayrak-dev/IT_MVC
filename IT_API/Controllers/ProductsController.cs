using IT_API.Data;
using IT_API.DTOs;
using IT_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_API.Controllers;

/// <summary>
/// Full CRUD for Northwind Products.
/// GET endpoints are public; write operations require a valid JWT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly NorthwindContext _context;

    public ProductsController(NorthwindContext context)
    {
        _context = context;
    }

    /// <summary>Get all products with category and supplier names.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .AsNoTracking()
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(ApiResponse<List<ProductDto>>.Ok(products));
    }

    /// <summary>Get a single product by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
            throw new KeyNotFoundException($"Product with ID {id} was not found.");

        return Ok(ApiResponse<ProductDto>.Ok(MapToDto(product)));
    }

    /// <summary>Search products by name (partial, case-insensitive).</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<List<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string name)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => p.ProductName.Contains(name))
            .AsNoTracking()
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(ApiResponse<List<ProductDto>>.Ok(products));
    }

    /// <summary>Get all products belonging to a category.</summary>
    [HttpGet("by-category/{categoryId:int}")]
    [ProducesResponseType(typeof(ApiResponse<List<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => p.CategoryId == categoryId)
            .AsNoTracking()
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(ApiResponse<List<ProductDto>>.Ok(products));
    }

    /// <summary>Create a new product. Requires authentication.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        var product = new Product
        {
            ProductName = request.ProductName,
            CategoryId = request.CategoryId,
            SupplierId = request.SupplierId,
            QuantityPerUnit = request.QuantityPerUnit,
            UnitPrice = request.UnitPrice,
            UnitsInStock = request.UnitsInStock,
            UnitsOnOrder = request.UnitsOnOrder,
            ReorderLevel = request.ReorderLevel,
            Discontinued = request.Discontinued
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Category).LoadAsync();
        await _context.Entry(product).Reference(p => p.Supplier).LoadAsync();

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ProductDto>.Created(MapToDto(product), "Product created."));
    }

    /// <summary>Update an existing product. Requires authentication.</summary>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            throw new KeyNotFoundException($"Product with ID {id} was not found.");

        product.ProductName = request.ProductName;
        product.CategoryId = request.CategoryId;
        product.SupplierId = request.SupplierId;
        product.QuantityPerUnit = request.QuantityPerUnit;
        product.UnitPrice = request.UnitPrice;
        product.UnitsInStock = request.UnitsInStock;
        product.UnitsOnOrder = request.UnitsOnOrder;
        product.ReorderLevel = request.ReorderLevel;
        product.Discontinued = request.Discontinued;

        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Category).LoadAsync();
        await _context.Entry(product).Reference(p => p.Supplier).LoadAsync();

        return Ok(ApiResponse<ProductDto>.Ok(MapToDto(product), "Product updated."));
    }

    /// <summary>Delete a product by ID. Requires authentication.</summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            throw new KeyNotFoundException($"Product with ID {id} was not found.");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, $"Product {id} deleted."));
    }

    private static ProductDto MapToDto(Product p) => new(
        p.ProductId,
        p.ProductName,
        p.CategoryId,
        p.Category?.CategoryName,
        p.SupplierId,
        p.Supplier?.CompanyName,
        p.QuantityPerUnit,
        p.UnitPrice,
        p.UnitsInStock,
        p.UnitsOnOrder,
        p.ReorderLevel,
        p.Discontinued);
}
