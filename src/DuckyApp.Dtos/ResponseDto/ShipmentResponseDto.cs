using DuckyApp.Dtos.Enums;

namespace DuckyApp.Dtos.ResponseDto;

public class ShipmentResponseDto
{
    public int Id { get; set; }

    public DeliveryMethodDto DeliveryMethod { get; set; }

    public int ServiceFee { get; set; }

    public string? ProxyService { get; set; }

    public int OtherFee { get; set; }

    public int InternationalShippingFee { get; set; }

    public string? Notes { get; set; }

    // 注文を3つまとめると int を超えることがあるので、long にする
    public long Total { get; set; }

    public List<PurchaseOrderResponseDto> Orders { get; set; } = [];
}
