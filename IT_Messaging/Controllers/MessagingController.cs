using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using IT_Messaging.Models;
using IT_Messaging.Services;

namespace IT_Messaging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagingController(
    RabbitMqPublisherService publisher,
    MessageStore store,
    IConfiguration config,
    ILogger<MessagingController> logger) : ControllerBase
{
    private const string Queue = "northwind-products";

    [HttpPost("publish")]
    public async Task<IActionResult> Publish()
    {
        var products = await FetchProductsAsync();
        foreach (var product in products)
            await publisher.PublishAsync(Queue, product);

        logger.LogInformation("Published {Count} products to RabbitMQ", products.Count);
        return Ok(new { published = products.Count, queue = Queue });
    }

    [HttpGet("messages")]
    public IActionResult GetMessages() => Ok(store.GetAll());

    private async Task<List<ProductMessage>> FetchProductsAsync()
    {
        var cs = config.GetConnectionString("Northwind")!;
        var results = new List<ProductMessage>();

        await using var conn = new SqlConnection(cs);
        await conn.OpenAsync();

        const string sql = """
            SELECT TOP 10
                p.ProductID,
                p.ProductName,
                ISNULL(c.CategoryName, 'N/A') AS Category,
                ISNULL(p.UnitPrice, 0)         AS UnitPrice
            FROM Products p
            LEFT JOIN Categories c ON c.CategoryID = p.CategoryID
            ORDER BY p.ProductID
            """;

        await using var cmd    = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new ProductMessage
            {
                ProductId   = reader.GetInt32(0),
                ProductName = reader.GetString(1),
                Category    = reader.GetString(2),
                UnitPrice   = reader.GetDecimal(3)
            });
        }

        return results;
    }
}
