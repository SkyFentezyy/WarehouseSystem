namespace Warehouse.Api.Models;

public enum MovementType
{
    Receipt,      // прихід
    Shipment,     // відвантаження
    WriteOff,     // списання
    TransferIn,   // переміщення (надходження на склад)
    TransferOut   // переміщення (вибуття зі складу)
}

// Залишок конкретної запчастини на конкретному складі
public class StockItem
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public Part? Part { get; set; }
    public int StorageId { get; set; }
    public Storage? Storage { get; set; }
    public int Quantity { get; set; }
    public string? Shelf { get; set; }   // місце зберігання, напр. A-1-2
}

// Журнал усіх рухів
public class StockMovement
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public Part? Part { get; set; }
    public int StorageId { get; set; }
    public Storage? Storage { get; set; }
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
