using DuckyApp.Dtos.Enums;
using System.ComponentModel.DataAnnotations;

namespace DuckyApp.Dtos.RequestDto;

public class UpdateShipmentRequestDto
{
    // required がないと、省略されたときに InternationalShipping に変わってしまう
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

    // 編集したあとに、この配送に入っている注文の番号をすべて送る
    [Required, MinLength(1)]
    public List<int> OrderIds { get; set; } = [];
}
