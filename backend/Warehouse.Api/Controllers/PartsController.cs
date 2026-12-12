using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;
using Warehouse.Api.Dtos;
using Warehouse.Api.Models;

namespace Warehouse.Api.Controllers;

[ApiController]
[Route("api/parts")]
public class PartsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PartsController(AppDbContext db) => _db = db;

    // GET api/parts?search=колодки&categoryId=2&brandId=1&lowOnly=true
    [HttpGet]
    public async Task<ActionResult<List<PartListItem>>> GetAll(
        [FromQuery] string? search, [FromQuery] int? categoryId,
        [FromQuery] int? brandId, [FromQuery] bool lowOnly = false)
    {
        var q = _db.Parts.AsNoTracking().Where(p => p.IsActive);
        if (categoryId.HasValue) q = q.Where(p => p.CategoryId == categoryId);
        if (brandId.HasValue) q = q.Where(p => p.BrandId == brandId);

        var items = await q.OrderBy(p => p.Name)
            .Select(p => new PartListItem(
                p.Id, p.Name, p.Sku, p.OemNumber, p.Brand!.Name, p.Category!.Name, p.Unit,
                p.PurchasePrice, p.SalePrice, p.MinStock,
                p.StockItems.Sum(s => s.Quantity), p.CompatibleCars))
            .ToListAsync();

        // пошук у пам'яті, бо SQLite не вміє регістронезалежний пошук для кирилиці
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            items = items.Where(i => Has(i.Name, term) || Has(i.Sku, term) || Has(i.OemNumber, term)
                                  || Has(i.CompatibleCars, term) || Has(i.Brand, term)).ToList();
        }
        if (lowOnly) items = items.Where(i => i.Quantity <= i.MinStock).ToList();

        return items;
    }

    private static bool Has(string? text, string term) =>
        text != null && text.Contains(term, StringComparison.OrdinalIgnoreCase);

    // GET api/parts/low-stock — запчастини з критичним залишком
    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock()
    {
        var result = await _db.Parts.AsNoTracking()
            .Where(p => p.IsActive && p.StockItems.Sum(s => s.Quantity) <= p.MinStock)
            .Select(p => new
            {
                p.Id, p.Name, p.Sku, p.OemNumber, p.MinStock,
                Quantity = p.StockItems.Sum(s => s.Quantity)
            })
            .OrderBy(p => p.Quantity)
            .ToListAsync();
        return Ok(result);
    }

    // GET api/parts/5 — картка запчастини з залишками по складах
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Parts.AsNoTracking()
            .Include(x => x.Brand).Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();

        var stock = await _db.StockItems.AsNoTracking()
            .Where(s => s.PartId == id)
            .Select(s => new { Storage = s.Storage!.Name, s.Quantity, s.Shelf })
            .ToListAsync();

        return Ok(new
        {
            p.Id, p.Name, p.Sku, p.OemNumber,
            Brand = p.Brand!.Name, Category = p.Category!.Name,
            p.Unit, p.PurchasePrice, p.SalePrice, p.MinStock,
            p.CompatibleCars, p.Description, p.IsActive, p.CreatedAt,
            TotalQuantity = stock.Sum(s => s.Quantity),
            Stock = stock
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(PartDto dto)
    {
        var error = await Validate(dto, null);
        if (error != null) return BadRequest(error);

        var part = new Part();
        Apply(part, dto);
        _db.Parts.Add(part);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = part.Id }, new { part.Id, part.Name, part.Sku });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PartDto dto)
    {
        var part = await _db.Parts.FindAsync(id);
        if (part is null) return NotFound();

        var error = await Validate(dto, id);
        if (error != null) return BadRequest(error);

        Apply(part, dto);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Якщо по запчастині були рухи, вона лише деактивується (історія зберігається)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var part = await _db.Parts.FindAsync(id);
        if (part is null) return NotFound();

        bool used = await _db.StockMovements.AnyAsync(m => m.PartId == id);
        if (used) part.IsActive = false;
        else _db.Parts.Remove(part);

        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static void Apply(Part part, PartDto dto)
    {
        part.Name = dto.Name.Trim();
        part.Sku = dto.Sku.Trim();
        part.OemNumber = dto.OemNumber?.Trim();
        part.BrandId = dto.BrandId;
        part.CategoryId = dto.CategoryId;
        part.Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "шт" : dto.Unit;
        part.PurchasePrice = dto.PurchasePrice;
        part.SalePrice = dto.SalePrice;
        part.MinStock = dto.MinStock;
        part.CompatibleCars = dto.CompatibleCars;
        part.Description = dto.Description;
    }

    private async Task<string?> Validate(PartDto dto, int? id)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Sku))
            return "Назва та артикул обов'язкові";
        if (dto.PurchasePrice < 0 || dto.SalePrice < 0 || dto.MinStock < 0)
            return "Ціни та мінімальний залишок не можуть бути від'ємними";
        if (!await _db.Brands.AnyAsync(b => b.Id == dto.BrandId)) return "Бренд не знайдено";
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId)) return "Категорію не знайдено";
        if (await _db.Parts.AnyAsync(p => p.Sku == dto.Sku && p.Id != (id ?? 0)))
            return "Запчастина з таким артикулом уже існує";
        return null;
    }
}
