namespace IT_Serilog.Dtos
{
    public record OrderDetailCreateRequest(
        int ProductId,
        decimal UnitPrice,
        short Quantity,
        double Discount
    );
}
