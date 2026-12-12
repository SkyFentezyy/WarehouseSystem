using Microsoft.AspNetCore.Mvc;
using Warehouse.Api.Data;
using Warehouse.Api.Models;

namespace Warehouse.Api.Controllers;

[Route("api/categories")]
public class CategoriesController : CrudController<Category>
{
    public CategoriesController(AppDbContext db) : base(db) { }
}

[Route("api/brands")]
public class BrandsController : CrudController<Brand>
{
    public BrandsController(AppDbContext db) : base(db) { }
}

[Route("api/suppliers")]
public class SuppliersController : CrudController<Supplier>
{
    public SuppliersController(AppDbContext db) : base(db) { }
}

[Route("api/customers")]
public class CustomersController : CrudController<Customer>
{
    public CustomersController(AppDbContext db) : base(db) { }
}

[Route("api/storages")]
public class StoragesController : CrudController<Storage>
{
    public StoragesController(AppDbContext db) : base(db) { }
}
