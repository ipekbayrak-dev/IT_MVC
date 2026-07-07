namespace IT_API.Models;

public class CustomerDemographic
{
    public string CustomerTypeId { get; set; } = null!;
    public string? CustomerDesc { get; set; }

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
