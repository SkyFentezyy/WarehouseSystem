using System.ComponentModel.DataAnnotations;

namespace Warehouse.Api.Models;

// Категорія запчастин (Фільтри, Гальма, Підвіска...)
public class Category : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
}

// Бренд / виробник (Bosch, Brembo...)
public class Brand : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(60)] public string? Country { get; set; }
}

public class Supplier : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(150)] public string Name { get; set; } = "";
    [MaxLength(100)] public string? ContactPerson { get; set; }
    [MaxLength(30)] public string? Phone { get; set; }
    [MaxLength(100)] public string? Email { get; set; }
}

public class Customer : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(150)] public string Name { get; set; } = "";
    [MaxLength(30)] public string? Phone { get; set; }
    [MaxLength(100)] public string? Email { get; set; }
}

// Склад (назва Storage, бо Warehouse збігається з назвою проєкту)
public class Storage : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(200)] public string? Address { get; set; }
}
