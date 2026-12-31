namespace DuckyApp.Dtos.ResponseDto;

public class PurchaseOrderResponseDto
{
    public int Id { get; set; }

    public int? ShipmentId { get; set; }

    public required string ShopName { get; set; }

    public DateOnly OrderDate { get; set; }

    public int DomesticShippingFee { get; set; }

    public int ServiceFee { get; set; }

    public List<PurchaseItemResponseDto> Items { get; set; } = [];

    public int Total { get; set; }
}
