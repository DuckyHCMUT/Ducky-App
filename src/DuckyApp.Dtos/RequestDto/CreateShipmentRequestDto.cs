using DuckyApp.Dtos.Enums;
using System.ComponentModel.DataAnnotations;

namespace DuckyApp.Dtos.RequestDto;

public class CreateShipmentRequestDto
{
    // required がないと、省略されたときに InternationalShipping で登録されてしまう
    public required DeliveryMethodDto DeliveryMethod { get; set; }

    [Range(0, 10_000_000)]
    public int ServiceFee { get; set; }

    [MaxLength(50)]
    public string? ProxyService { get; set; }

    [Range(0, 10_000_000)]
    public int OtherFee { get; set; }

    [Range(0, 10_000_000)]
    public int InternationalShippingFee { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required, MinLength(1)]
    public List<int> OrderIds { get; set; } = [];
}
