using DuckyApp.Dtos.Validation;
using System.ComponentModel.DataAnnotations;

namespace DuckyApp.Dtos.RequestDto;

public class CreatePurchaseOrderRequestDto
{
    [Required, MaxLength(50)]
    public required string ShopName { get; set; }

    // required がないと、省略されたときに 0001-01-01 で登録されてしまう
    public required DateOnly OrderDate { get; set; }

    [Range(0, 10_000_000)]
    public int DomesticShippingFee { get; set; }

    [Range(0, 10_000_000)]
    public int ServiceFee { get; set; }

    // 金額と個数に上限を付けて、合計が int に収まるようにする
    [Required, MinLength(1), MaxLength(100), NoNullItems]
    public List<CreatePurchaseItemRequestDto> Items { get; set; } = [];
}
