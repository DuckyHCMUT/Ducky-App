using AutoMapper;
using DuckyApp.Business.Interfaces;
using DuckyApp.Domain;
using DuckyApp.Dtos.RequestDto;
using DuckyApp.Dtos.ResponseDto;
using DuckyApp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DuckyApp.Business.Services;

public class ShipmentService(DuckyDbContext db, IMapper mapper) : IShipmentService
{
    public async Task<List<ShipmentResponseDto>> GetAllAsync()
    {
        var shipments = await db.Shipments
            .AsNoTracking() // 読むだけなので、変更を追跡しない
            .Include(x => x.Orders)
            .ThenInclude(x => x.Items) // 合計の計算に商品が必要
            .OrderByDescending(x => x.Id) // あとに登録したものを先にする
            .ToListAsync();

        return mapper.Map<List<ShipmentResponseDto>>(shipments);
    }

    public async Task<ShipmentResponseDto?> GetByIdAsync(int shipmentId)
    {
        var shipment = await db.Shipments
            .AsNoTracking() // 読むだけなので、変更を追跡しない
            .Include(x => x.Orders)
            .ThenInclude(x => x.Items) // 合計の計算に商品が必要
            .FirstOrDefaultAsync(x => x.Id == shipmentId);

        return shipment is null
            ? null
            : mapper.Map<ShipmentResponseDto>(shipment);
    }

    // 配送に入れられない注文が1つでもあれば、登録せずに null を返す
    public async Task<ShipmentResponseDto?> CreateAsync(CreateShipmentRequestDto requestDto)
    {
        // 同じ番号が2回あっても、下の件数の比較が正しくなるようにする
        var orderIds = requestDto.OrderIds.Distinct().ToList();

        // 変更を保存するので、AsNoTracking は付けない
        var orders = await db.PurchaseOrders
            .Include(x => x.Items) // 合計の計算に商品が必要
            .Where(x => orderIds.Contains(x.Id) && x.ShipmentId == null) // まだ配送に入っていない注文だけ
            .ToListAsync();

        // 件数が足りなければ、存在しない注文か、別の配送に入っている注文がある
        if (orders.Count != orderIds.Count)
        {
            return null;
        }

        var shipment = mapper.Map<Shipment>(requestDto);
        shipment.Orders = orders;

        db.Shipments.Add(shipment);
        await db.SaveChangesAsync(); // ここで shipment.Id と、注文の ShipmentId に番号が入る

        return mapper.Map<ShipmentResponseDto>(shipment);
    }

    public async Task<bool> DeleteAsync(int shipmentId)
    {
        var shipment = await db.Shipments.FindAsync(shipmentId);
        if (shipment is null)
        {
            return false;
        }

        db.Shipments.Remove(shipment); // 注文は消えず、DB が ShipmentId を null に戻す
        await db.SaveChangesAsync();

        return true;
    }
}
