namespace IT_API.Models;

public class Territory
{
    public string TerritoryId { get; set; } = null!;
    public string TerritoryDescription { get; set; } = null!;
    public int RegionId { get; set; }

    public Region Region { get; set; } = null!;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
