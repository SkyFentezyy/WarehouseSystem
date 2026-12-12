using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;

namespace Warehouse.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        // суми рахуємо в пам'яті: SQLite не вміє агрегувати decimal
        var stock = await _db.StockItems.AsNoTracking()
            .Select(s => new { s.Quantity, s.Part!.PurchasePrice, s.Part.SalePrice })
            .ToListAsync();

        var lowCount = await _db.Parts
            .CountAsync(p => p.IsActive && p.StockItems.Sum(s => s.Quantity) <= p.MinStock);

        var recent = await _db.StockMovements.AsNoTracking()
            .OrderByDescending(m => m.CreatedAt).Take(5)
            .Select(m => new { Part = m.Part!.Name, Storage = m.Storage!.Name, m.Type, m.Quantity, m.CreatedAt })
            .ToListAsync();

        return Ok(new
        {
            PartsCount = await _db.Parts.CountAsync(p => p.IsActive),
            StoragesCount = await _db.Storages.CountAsync(),
            TotalUnits = stock.Sum(s => s.Quantity),
            StockValuePurchase = stock.Sum(s => s.Quantity * s.PurchasePrice),
            StockValueSale = stock.Sum(s => s.Quantity * s.SalePrice),
            LowStockCount = lowCount,
            RecentMovements = recent
        });
    }
}
