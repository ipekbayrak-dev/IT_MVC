namespace IT_RepositoryPattern.Models.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTimeOffset Date { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
