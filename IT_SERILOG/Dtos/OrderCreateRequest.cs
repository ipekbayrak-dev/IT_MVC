namespace IT_Serilog.Dtos
{
    public record OrderCreateRequest(

        string CustomerId,
        int EmployeeId,
        DateTime Date,
        ICollection<OrderDetailCreateRequest> Items
    );
}
