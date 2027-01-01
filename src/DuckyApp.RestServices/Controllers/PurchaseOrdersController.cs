using DuckyApp.Business.Interfaces;
using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;
using Microsoft.AspNetCore.Mvc;

namespace DuckyApp.RestServices.Controllers;

[ApiController] // 入力が正しくないとき、自動で400を返す
[Route("api/purchase-orders")]
public class PurchaseOrdersController(IPurchaseOrderService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PurchaseOrderResponseDto>>> GetAll()
    {
        return await service.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PurchaseOrderResponseDto>> GetById(int id)
    {
        var order = await service.GetByIdAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        return order;
    }

    [HttpPost]
    public async Task<ActionResult<PurchaseOrderResponseDto>> Create(CreatePurchaseOrderRequestDto requestDto)
    {
        var order = await service.CreateAsync(requestDto);

        // 201と一緒に、登録した注文のURLをLocationヘッダーで返す
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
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
    public async Task<ActionResult<PurchaseOrderResponseDto>> Update(int id, UpdatePurchaseOrderRequestDto order)
    {
        var updatedOrder = await service.UpdateAsync(id, order);
        if (updatedOrder is null)
        {
            return NotFound();
        }

        return updatedOrder;
    }
}
