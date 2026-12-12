using Warehouse.Api.Models;

namespace Warehouse.Api.Data;

// Наповнює порожню БД демо-даними (номери деталей умовні)
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Parts.Any()) return;

        var categories = new[] { "Двигун", "Гальмівна система", "Підвіска", "Фільтри", "Електрика", "Масла та рідини", "Трансмісія", "Кузовні деталі" }
            .Select(n => new Category { Name = n }).ToList();

        var brands = new List<Brand>
        {
            new() { Name = "Bosch", Country = "Німеччина" },
            new() { Name = "Brembo", Country = "Італія" },
            new() { Name = "Mann-Filter", Country = "Німеччина" },
            new() { Name = "Sachs", Country = "Німеччина" },
            new() { Name = "Gates", Country = "США" },
            new() { Name = "NGK", Country = "Японія" },
            new() { Name = "Castrol", Country = "Велика Британія" },
            new() { Name = "Lemförder", Country = "Німеччина" },
        };

        var storages = new List<Storage>
        {
            new() { Name = "Основний склад", Address = "вул. Складська, 1" },
            new() { Name = "Склад-магазин", Address = "вул. Торгова, 15" },
        };

        var suppliers = new List<Supplier>
        {
            new() { Name = "ТОВ «АвтоДжерело»", ContactPerson = "Олег Мельник", Phone = "+380501112233", Email = "sales@avtodzherelo.example" },
            new() { Name = "Euro Parts Ukraine", ContactPerson = "Ірина Коваль", Phone = "+380671234567", Email = "order@europarts.example" },
        };

        var customers = new List<Customer>
        {
            new() { Name = "СТО «Автомайстер»", Phone = "+380931112233" },
            new() { Name = "Роздрібний покупець" },
        };

        db.AddRange(categories);
        db.AddRange(brands);
        db.AddRange(storages);
        db.AddRange(suppliers);
        db.AddRange(customers);
        db.SaveChanges();

        int Cat(string n) => categories.First(c => c.Name == n).Id;
        int Br(string n) => brands.First(b => b.Name == n).Id;

        var parts = new List<Part>
        {
            new() { Name = "Фільтр масляний", Sku = "FLT-0001", OemNumber = "W712/95", BrandId = Br("Mann-Filter"), CategoryId = Cat("Фільтри"), PurchasePrice = 180m, SalePrice = 260m, MinStock = 10, CompatibleCars = "VW Golf IV, Passat B5, Audi A4 B6" },
            new() { Name = "Фільтр повітряний", Sku = "FLT-0002", OemNumber = "C27009", BrandId = Br("Mann-Filter"), CategoryId = Cat("Фільтри"), PurchasePrice = 210m, SalePrice = 310m, MinStock = 8, CompatibleCars = "Skoda Octavia A5, VW Golf V" },
            new() { Name = "Гальмівні колодки передні", Sku = "BRK-0001", OemNumber = "P85020", BrandId = Br("Brembo"), CategoryId = Cat("Гальмівна система"), PurchasePrice = 1150m, SalePrice = 1650m, MinStock = 8, CompatibleCars = "VW Golf VI, Skoda Octavia A5" },
            new() { Name = "Гальмівний диск передній", Sku = "BRK-0002", OemNumber = "09A42611", BrandId = Br("Brembo"), CategoryId = Cat("Гальмівна система"), PurchasePrice = 1450m, SalePrice = 2100m, MinStock = 6, CompatibleCars = "Audi A4 B7, Passat B6" },
            new() { Name = "Амортизатор передній", Sku = "SUS-0001", OemNumber = "314868", BrandId = Br("Sachs"), CategoryId = Cat("Підвіска"), PurchasePrice = 1900m, SalePrice = 2750m, MinStock = 4, CompatibleCars = "Toyota Camry XV50" },
            new() { Name = "Свічка запалювання", Sku = "ENG-0001", OemNumber = "BKR6E", BrandId = Br("NGK"), CategoryId = Cat("Двигун"), PurchasePrice = 95m, SalePrice = 150m, MinStock = 20, CompatibleCars = "Універсальна, бензинові двигуни" },
            new() { Name = "Комплект ГРМ", Sku = "ENG-0002", OemNumber = "K015578XS", BrandId = Br("Gates"), CategoryId = Cat("Двигун"), PurchasePrice = 1650m, SalePrice = 2400m, MinStock = 5, CompatibleCars = "Opel Astra G, Zafira A" },
            new() { Name = "Моторна олива 5W-30 4л", Sku = "OIL-0001", OemNumber = "5W30-4L", BrandId = Br("Castrol"), CategoryId = Cat("Масла та рідини"), PurchasePrice = 1250m, SalePrice = 1750m, MinStock = 10, CompatibleCars = "Універсальна" },
            new() { Name = "Акумулятор 60Ah", Sku = "ELC-0001", OemNumber = "S4005", BrandId = Br("Bosch"), CategoryId = Cat("Електрика"), PurchasePrice = 2900m, SalePrice = 3900m, MinStock = 5, CompatibleCars = "Універсальний 12V" },
            new() { Name = "Лампа H7 12V", Sku = "ELC-0002", OemNumber = "1987302071", BrandId = Br("Bosch"), CategoryId = Cat("Електрика"), PurchasePrice = 120m, SalePrice = 190m, MinStock = 15, CompatibleCars = "Універсальна" },
            new() { Name = "Комплект зчеплення", Sku = "TRN-0001", OemNumber = "3000951059", BrandId = Br("Sachs"), CategoryId = Cat("Трансмісія"), PurchasePrice = 4200m, SalePrice = 5800m, MinStock = 3, CompatibleCars = "Ford Focus II, Mondeo IV" },
            new() { Name = "Стійка стабілізатора", Sku = "SUS-0002", OemNumber = "2735101", BrandId = Br("Lemförder"), CategoryId = Cat("Підвіска"), PurchasePrice = 260m, SalePrice = 390m, MinStock = 10, CompatibleCars = "BMW 3 E46, E90" },
        };
        db.Parts.AddRange(parts);
        db.SaveChanges();

        // залишки на основному складі (деякі нижче мінімуму, щоб бачити сповіщення)
        var qty = new[] { 50, 35, 8, 20, 4, 60, 12, 25, 3, 40, 15, 30 };
        var rnd = new Random(42);

        for (int i = 0; i < parts.Count; i++)
        {
            var part = parts[i];
            var main = storages[0];

            db.StockItems.Add(new StockItem { PartId = part.Id, StorageId = main.Id, Quantity = qty[i], Shelf = $"A-{i / 4 + 1}-{i % 4 + 1}" });

            // прихід (залишок + 5) і продаж 5 штук = підсумок qty[i]
            db.StockMovements.Add(new StockMovement
            {
                PartId = part.Id, StorageId = main.Id, Type = MovementType.Receipt, Quantity = qty[i] + 5,
                UnitPrice = part.PurchasePrice, SupplierId = suppliers[i % 2].Id,
                Comment = "Початкове надходження", CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(10, 30))
            });
            db.StockMovements.Add(new StockMovement
            {
                PartId = part.Id, StorageId = main.Id, Type = MovementType.Shipment, Quantity = 5,
                UnitPrice = part.SalePrice, CustomerId = customers[i % 2].Id,
                Comment = "Продаж", CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 9))
            });

            // частина товарів є ще й у магазині
            if (i % 3 == 0)
            {
                var shop = storages[1];
                db.StockItems.Add(new StockItem { PartId = part.Id, StorageId = shop.Id, Quantity = 10, Shelf = $"M-{i / 3 + 1}" });
                db.StockMovements.Add(new StockMovement
                {
                    PartId = part.Id, StorageId = shop.Id, Type = MovementType.Receipt, Quantity = 10,
                    UnitPrice = part.PurchasePrice, SupplierId = suppliers[0].Id,
                    Comment = "Поставка в магазин", CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 9))
                });
            }
        }
        db.SaveChanges();
    }
}
