using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;

namespace DuckyApp.Business.Interfaces;

public interface IShipmentService
{
    Task<List<ShipmentResponseDto>> GetAllAsync();
    Task<ShipmentResponseDto?> GetByIdAsync(int shipmentId);
    Task<ShipmentResponseDto?> CreateAsync(CreateShipmentRequestDto requestDto);
    Task<bool> DeleteAsync(int shipmentId);
    Task<ShipmentResponseDto?> UpdateAsync(int shipmentId, UpdateShipmentRequestDto requestDto);
}
