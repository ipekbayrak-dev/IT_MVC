using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IT_Serilog.Models;
using IT_Serilog.Dtos;

[Route("api/orders")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly NorthwindContext _context;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(NorthwindContext context, ILogger<OrdersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/Order
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrder()
    {
        return await _context.Orders.ToListAsync();
    }

    // GET: api/Order/5
    [HttpGet("{orderid}")]
    public async Task<ActionResult<Order>> GetOrder(int orderid)
    {
        var order = await _context.Orders.FindAsync(orderid);

        if (order == null)
        {
            return NotFound();
        }

        return order;
    }

    // PUT: api/Order/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{orderid}")]
    public async Task<IActionResult> PutOrder(int? orderid, Order order)
    {
        if (orderid != order.OrderId)
        {
            return BadRequest();
        }

        _context.Entry(order).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OrderExists(orderid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Order
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Order>> PostOrder(OrderCreateRequest request)
    {
        _logger.LogInformation("Creating a new order for customer ID: {CustomerId}", request.CustomerId);

        try
        {
            _logger.LogInformation("Adding order to the database context.");

            if (request.Items.Count > 100)
            {
                _logger.LogWarning("Order for customer ID: {CustomerId} has more than 100 order details. This may cause performance issues.", request.CustomerId);
            }

            var o = new Order
            {
                CustomerId = request.CustomerId,
                EmployeeId = request.EmployeeId,
                OrderDate = request.Date,
            };

            _context.Orders.Add(o);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrder", new { orderid = o.OrderId }, o);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating a new order for customer ID: {CustomerId}", request.CustomerId);
            throw;
        }
    }

    // DELETE: api/Order/5
    [HttpDelete("{orderid}")]
    public async Task<IActionResult> DeleteOrder(int? orderid)
    {
        _logger.LogInformation("Deleting order with ID: {OrderId}", orderid);
        var order = await _context.Orders.FindAsync(orderid);
        if (order == null)
        {
            _logger.LogWarning("Order with ID: {OrderId} not found.", orderid);
            return NotFound();
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Order with ID: {OrderId} deleted successfully.", orderid);

        return NoContent();
    }

    private bool OrderExists(int? orderid)
    {
        return _context.Orders.Any(e => e.OrderId == orderid);
    }
}
