using System.ComponentModel.DataAnnotations;

namespace DuckyApp.Dtos.RequestDto;

public class CreatePurchaseOrderRequestDto
{
    [Required, MaxLength(50)]
    public required string ShopName { get; set; }

    // required がないと、省略されたときに 0001-01-01 で登録されてしまう
    public required DateOnly OrderDate { get; set; }

    [Range(0, int.MaxValue)]
    public int DomesticShippingFee { get; set; }

    [Range(0, int.MaxValue)]
    public int ServiceFee { get; set; }

    [Required, MinLength(1)]
    public List<CreatePurchaseItemRequestDto> Items { get; set; } = [];
}
