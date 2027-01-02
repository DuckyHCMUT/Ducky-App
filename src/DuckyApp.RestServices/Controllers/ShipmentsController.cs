using DuckyApp.Business.Interfaces;
using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;
using Microsoft.AspNetCore.Mvc;

namespace DuckyApp.RestServices.Controllers;

[ApiController] // 入力が正しくないとき、自動で400を返す
[Route("api/shipments")]
public class ShipmentsController(IShipmentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ShipmentResponseDto>>> GetAll()
    {
        return await service.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ShipmentResponseDto>> GetById(int id)
    {
        var shipment = await service.GetByIdAsync(id);
        if (shipment is null)
        {
            return NotFound();
        }

        return shipment;
    }

    [HttpPost]
    public async Task<ActionResult<ShipmentResponseDto>> Create(CreateShipmentRequestDto requestDto)
    {
        var shipment = await service.CreateAsync(requestDto);
        if (shipment is null)
        {
            // 自動の400と同じ形で、理由を返す
            ModelState.AddModelError(
                nameof(requestDto.OrderIds),
                "存在しない注文か、すでに別の配送に入っている注文があります。");
            return ValidationProblem(ModelState);
        }

        // 201と一緒に、登録した配送のURLをLocationヘッダーで返す
        return CreatedAtAction(nameof(GetById), new { id = shipment.Id }, shipment);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ShipmentResponseDto>> Update(int id, UpdateShipmentRequestDto requestDto)
    {
        // 入れられない注文があるときは、OrderUnavailableExceptionHandler が400を返す
        var shipment = await service.UpdateAsync(id, requestDto);
        if (shipment is null)
        {
            return NotFound();
        }

        return shipment;
    }
}
