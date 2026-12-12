using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;
using Warehouse.Api.Dtos;
using Warehouse.Api.Models;

namespace Warehouse.Api.Controllers;

[ApiController]
[Route("api/stock")]
public class StockController : ControllerBase
{
    private readonly AppDbContext _db;
    public StockController(AppDbContext db) => _db = db;

    // GET api/stock?storageId=1&partId=3 — залишки по складах
    [HttpGet]
    public async Task<IActionResult> GetStock([FromQuery] int? storageId, [FromQuery] int? partId)
    {
        var q = _db.StockItems.AsNoTracking().AsQueryable();
        if (storageId.HasValue) q = q.Where(s => s.StorageId == storageId);
        if (partId.HasValue) q = q.Where(s => s.PartId == partId);

        var result = await q.OrderBy(s => s.Part!.Name)
            .Select(s => new
            {
                s.Id, s.PartId, Part = s.Part!.Name, Sku = s.Part.Sku,
                s.StorageId, Storage = s.Storage!.Name, s.Quantity, s.Shelf
            })
            .ToListAsync();
        return Ok(result);
    }

    // POST api/stock/receipt — прихід від постачальника
    [HttpPost("receipt")]
    public async Task<IActionResult> Receipt(StockOperationDto dto)
    {
        var (part, storage, err) = await Check(dto.PartId, dto.StorageId, dto.Quantity);
        if (err != null) return err;

        if (dto.SupplierId.HasValue && !await _db.Suppliers.AnyAsync(s => s.Id == dto.SupplierId))
            return NotFound("Постачальника не знайдено");

        var item = await _db.StockItems.FirstOrDefaultAsync(s => s.PartId == dto.PartId && s.StorageId == dto.StorageId);
        if (item is null)
        {
            item = new StockItem { PartId = dto.PartId, StorageId = dto.StorageId };
            _db.StockItems.Add(item);
        }
        item.Quantity += dto.Quantity;
        if (!string.IsNullOrWhiteSpace(dto.Shelf)) item.Shelf = dto.Shelf;

        _db.StockMovements.Add(new StockMovement
        {
            PartId = dto.PartId, StorageId = dto.StorageId, Type = MovementType.Receipt,
            Quantity = dto.Quantity, UnitPrice = dto.UnitPrice ?? part!.PurchasePrice,
            SupplierId = dto.SupplierId, Comment = dto.Comment
        });

        await _db.SaveChangesAsync();   // одна транзакція: залишок + журнал
        return Ok(new { Part = part!.Name, Storage = storage!.Name, item.Quantity });
    }

    // POST api/stock/shipment — відвантаження клієнту
    [HttpPost("shipment")]
    public Task<IActionResult> Shipment(StockOperationDto dto) => Outgoing(dto, MovementType.Shipment);

    // POST api/stock/writeoff — списання (брак, пошкодження, втрата)
    [HttpPost("writeoff")]
    public Task<IActionResult> WriteOff(StockOperationDto dto) => Outgoing(dto, MovementType.WriteOff);

    private async Task<IActionResult> Outgoing(StockOperationDto dto, MovementType type)
    {
        var (part, storage, err) = await Check(dto.PartId, dto.StorageId, dto.Quantity);
        if (err != null) return err;

        if (type == MovementType.WriteOff && string.IsNullOrWhiteSpace(dto.Comment))
            return BadRequest("Для списання вкажіть причину в полі comment");

        if (type == MovementType.Shipment && dto.CustomerId.HasValue
            && !await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId))
            return NotFound("Клієнта не знайдено");

        var item = await _db.StockItems.FirstOrDefaultAsync(s => s.PartId == dto.PartId && s.StorageId == dto.StorageId);
        if (item is null || item.Quantity < dto.Quantity)
            return BadRequest($"Недостатньо товару. Доступно: {item?.Quantity ?? 0}");

        item.Quantity -= dto.Quantity;

        _db.StockMovements.Add(new StockMovement
        {
            PartId = dto.PartId, StorageId = dto.StorageId, Type = type, Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice ?? (type == MovementType.Shipment ? part!.SalePrice : part!.PurchasePrice),
            CustomerId = type == MovementType.Shipment ? dto.CustomerId : null,
            Comment = dto.Comment
        });

        await _db.SaveChangesAsync();
        return Ok(new { Part = part!.Name, Storage = storage!.Name, item.Quantity });
    }

    // POST api/stock/transfer — переміщення між складами
    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(TransferDto dto)
    {
        if (dto.Quantity <= 0) return BadRequest("Кількість має бути більше 0");
        if (dto.FromStorageId == dto.ToStorageId) return BadRequest("Склади збігаються");

        var part = await _db.Parts.FindAsync(dto.PartId);
        if (part is null) return NotFound("Запчастину не знайдено");
        if (!await _db.Storages.AnyAsync(s => s.Id == dto.ToStorageId))
            return NotFound("Склад призначення не знайдено");

        var from = await _db.StockItems.FirstOrDefaultAsync(s => s.PartId == dto.PartId && s.StorageId == dto.FromStorageId);
        if (from is null || from.Quantity < dto.Quantity)
            return BadRequest($"Недостатньо товару на складі-джерелі. Доступно: {from?.Quantity ?? 0}");

        var to = await _db.StockItems.FirstOrDefaultAsync(s => s.PartId == dto.PartId && s.StorageId == dto.ToStorageId);
        if (to is null)
        {
            to = new StockItem { PartId = dto.PartId, StorageId = dto.ToStorageId };
            _db.StockItems.Add(to);
        }

        from.Quantity -= dto.Quantity;
        to.Quantity += dto.Quantity;

        _db.StockMovements.Add(new StockMovement { PartId = dto.PartId, StorageId = dto.FromStorageId, Type = MovementType.TransferOut, Quantity = dto.Quantity, UnitPrice = part.PurchasePrice, Comment = dto.Comment });
        _db.StockMovements.Add(new StockMovement { PartId = dto.PartId, StorageId = dto.ToStorageId, Type = MovementType.TransferIn, Quantity = dto.Quantity, UnitPrice = part.PurchasePrice, Comment = dto.Comment });

        await _db.SaveChangesAsync();
        return Ok(new { FromQuantity = from.Quantity, ToQuantity = to.Quantity });
    }

    // GET api/stock/movements?partId=1&storageId=1&type=Receipt&limit=100
    [HttpGet("movements")]
    public async Task<IActionResult> Movements(
        [FromQuery] int? partId, [FromQuery] int? storageId,
        [FromQuery] MovementType? type, [FromQuery] int limit = 100)
    {
        var q = _db.StockMovements.AsNoTracking().AsQueryable();
        if (partId.HasValue) q = q.Where(m => m.PartId == partId);
        if (storageId.HasValue) q = q.Where(m => m.StorageId == storageId);
        if (type.HasValue) q = q.Where(m => m.Type == type);

        var result = await q.OrderByDescending(m => m.CreatedAt)
            .Take(Math.Clamp(limit, 1, 500))
            .Select(m => new
            {
                m.Id, Part = m.Part!.Name, Sku = m.Part.Sku, Storage = m.Storage!.Name,
                m.Type, m.Quantity, m.UnitPrice,
                Supplier = m.Supplier!.Name, Customer = m.Customer!.Name,
                m.Comment, m.CreatedAt
            })
            .ToListAsync();
        return Ok(result);
    }

    private async Task<(Part?, Storage?, IActionResult?)> Check(int partId, int storageId, int qty)
    {
        if (qty <= 0) return (null, null, BadRequest("Кількість має бути більше 0"));
        var part = await _db.Parts.FindAsync(partId);
        if (part is null || !part.IsActive) return (null, null, NotFound("Запчастину не знайдено"));
        var storage = await _db.Storages.FindAsync(storageId);
        if (storage is null) return (null, null, NotFound("Склад не знайдено"));
        return (part, storage, null);
    }
}
