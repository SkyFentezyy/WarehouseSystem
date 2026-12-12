namespace Warehouse.Api.Dtos;

public record PartDto(
    string Name, string Sku, string? OemNumber, int BrandId, int CategoryId, string Unit,
    decimal PurchasePrice, decimal SalePrice, int MinStock, string? CompatibleCars, string? Description);

public record PartListItem(
    int Id, string Name, string Sku, string? OemNumber, string Brand, string Category, string Unit,
    decimal PurchasePrice, decimal SalePrice, int MinStock, int Quantity, string? CompatibleCars);

public record StockOperationDto(
    int PartId, int StorageId, int Quantity, decimal? UnitPrice,
    int? SupplierId, int? CustomerId, string? Shelf, string? Comment);

public record TransferDto(int PartId, int FromStorageId, int ToStorageId, int Quantity, string? Comment);
