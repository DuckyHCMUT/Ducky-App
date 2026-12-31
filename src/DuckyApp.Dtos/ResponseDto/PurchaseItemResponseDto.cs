namespace DuckyApp.Dtos.ResponseDto;

public class PurchaseItemResponseDto
{
    public int Id { get; set; }

    public int PurchaseOrderId { get; set; }

    public required string ProductName { get; set; }

    public int Quantity { get; set; }

    public int Subtotal { get; set; }
}
