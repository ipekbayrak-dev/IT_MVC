namespace IT_API.Models;

public class Region
{
    public int RegionId { get; set; }
    public string RegionDescription { get; set; } = null!;

    public ICollection<Territory> Territories { get; set; } = new List<Territory>();
}
