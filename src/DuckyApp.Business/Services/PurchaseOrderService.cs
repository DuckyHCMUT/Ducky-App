using AutoMapper;
using DuckyApp.Business.Exceptions;
using DuckyApp.Business.Interfaces;
using DuckyApp.Domain;
using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;
using DuckyApp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DuckyApp.Business.Services;

public class PurchaseOrderService(DuckyDbContext db, IMapper mapper) : IPurchaseOrderService
{
    public async Task<List<PurchaseOrderResponseDto>> GetAllAsync()
    {
        var orders = await db.PurchaseOrders
            .AsNoTracking() // 読むだけなので、変更を追跡しない
            .Include(x => x.Items) // 合計の計算に商品が必要
            .OrderByDescending(x => x.OrderDate)
            .ThenByDescending(x => x.Id) // 同じ日の注文は、あとに登録したものを先にする
            .ToListAsync();

        return mapper.Map<List<PurchaseOrderResponseDto>>(orders);
    }

    public async Task<PurchaseOrderResponseDto?> GetByIdAsync(int orderId)
    {
        var order = await db.PurchaseOrders
            .AsNoTracking() // 読むだけなので、変更を追跡しない
            .Include(x => x.Items) // 商品も一緒に読み込む
            .FirstOrDefaultAsync(x => x.Id == orderId);

        return order is null
            ? null
            : mapper.Map<PurchaseOrderResponseDto>(order);
    }

    public async Task<PurchaseOrderResponseDto> CreateAsync(CreatePurchaseOrderRequestDto requestDto)
    {
        var order = mapper.Map<PurchaseOrder>(requestDto);

        db.PurchaseOrders.Add(order);
        await db.SaveChangesAsync(); // ここで order.Id に DB の番号が入る

        return mapper.Map<PurchaseOrderResponseDto>(order);
    }

    public async Task<bool> DeleteAsync(int orderId)
    {
        var order = await db.PurchaseOrders.FindAsync(orderId);
        if (order is null)
        {
            return false;
        }

        ThrowIfShipped(order);

        db.PurchaseOrders.Remove(order); // 商品は DB のカスケード削除で一緒に消える
        await db.SaveChangesAsync();

        return true;
    }

    public async Task<PurchaseOrderResponseDto?> UpdateAsync(int orderId, UpdatePurchaseOrderRequestDto requestDto)
    {
        var order = await db.PurchaseOrders
            .Include(x => x.Items) // 商品も一緒に読み込む
            .FirstOrDefaultAsync(x => x.Id == orderId);

        if (order is null)
        {
            return null;
        }

        ThrowIfShipped(order);

        mapper.Map(requestDto, order); // 追跡中の order を上書きする
        await db.SaveChangesAsync();
        return mapper.Map<PurchaseOrderResponseDto>(order);
    }

    /// <summary>
    /// 配送に入っている注文なら、例外を投げる
    /// </summary>
    /// <param name="order"></param>
    /// <returns></returns>
    /// <exception cref="OrderLockedException"></exception>
    private static void ThrowIfShipped(PurchaseOrder order)
    {
        if (order.ShipmentId is not null)
        {
            throw new OrderLockedException();
        }
    }
}
