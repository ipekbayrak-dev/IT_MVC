namespace IT_Messaging.Models;

public class ProductMessage
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}

public class ReceivedMessage
{
    public string Queue { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
}
