using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;

namespace DuckyApp.Business.Interfaces;

public interface IPurchaseOrderService
{
    Task<List<PurchaseOrderResponseDto>> GetAllAsync();
    Task<PurchaseOrderResponseDto?> GetByIdAsync(int orderId);
    Task<PurchaseOrderResponseDto> CreateAsync(CreatePurchaseOrderRequestDto requestDto);
    Task<bool> DeleteAsync(int orderId);
    Task<PurchaseOrderResponseDto?> UpdateAsync(int orderId, UpdatePurchaseOrderRequestDto requestDto);
}
