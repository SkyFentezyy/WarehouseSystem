# Warehouse System

Система обліку складу запчастин: довідники, залишки, операції зі складом та аналітичний дашборд.

## Технології

- C# / .NET 9, ASP.NET Core Web API
- Entity Framework Core + SQLite
- Swagger / OpenAPI

## Структура

- `backend/Warehouse.Api/` — основний Web API
  - `Controllers/` — CRUD, залишки, довідники, дашборд
  - `Models/` — доменні моделі
  - `Data/` — контекст EF Core та міграції
  - `Services/` — бізнес-логіка
- `analytics-service/` — допоміжний аналітичний сервіс

## Запуск

```bash
cd backend/Warehouse.Api
dotnet restore
dotnet run
```

Swagger UI буде доступний за адресою `http://localhost:5000/swagger` (порт дивіться у виводі `dotnet run`).

База даних SQLite створюється автоматично під час запуску; міграції знаходяться у `backend/Warehouse.Api/Migrations`.
