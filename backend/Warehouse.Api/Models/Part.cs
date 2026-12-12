using System.ComponentModel.DataAnnotations;

namespace Warehouse.Api.Models;

public class Part
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Name { get; set; } = "";
    [Required, MaxLength(50)] public string Sku { get; set; } = "";      // внутрішній артикул
    [MaxLength(50)] public string? OemNumber { get; set; }               // каталожний (OEM) номер

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string Unit { get; set; } = "шт";
    public decimal PurchasePrice { get; set; }   // ціна закупівлі
    public decimal SalePrice { get; set; }       // ціна продажу
    public int MinStock { get; set; }            // мінімальний залишок

    [MaxLength(500)] public string? CompatibleCars { get; set; }         // сумісні авто
    [MaxLength(1000)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<StockItem> StockItems { get; set; } = new();
}
