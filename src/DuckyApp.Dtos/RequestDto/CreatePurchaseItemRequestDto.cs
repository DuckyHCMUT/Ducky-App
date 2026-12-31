using System.ComponentModel.DataAnnotations;

namespace DuckyApp.Dtos.RequestDto;

public class CreatePurchaseItemRequestDto
{
    [Required, MaxLength(500)]
    public required string ProductName { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int Subtotal { get; set; }
}
