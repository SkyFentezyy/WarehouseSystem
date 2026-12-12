using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;
using Warehouse.Api.Models;

namespace Warehouse.Api.Controllers;

// Універсальний CRUD для простих довідників
[ApiController]
public abstract class CrudController<T> : ControllerBase where T : class, IEntity
{
    protected readonly AppDbContext Db;
    protected CrudController(AppDbContext db) => Db = db;

    [HttpGet]
    public async Task<ActionResult<List<T>>> GetAll() =>
        await Db.Set<T>().AsNoTracking().OrderBy(x => x.Id).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<T>> GetById(int id)
    {
        var item = await Db.Set<T>().FindAsync(id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<T>> Create(T item)
    {
        item.Id = 0;
        Db.Set<T>().Add(item);
        await Db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, T item)
    {
        if (!await Db.Set<T>().AnyAsync(x => x.Id == id)) return NotFound();
        item.Id = id;
        Db.Set<T>().Update(item);
        await Db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await Db.Set<T>().FindAsync(id);
        if (item is null) return NotFound();
        try
        {
            Db.Set<T>().Remove(item);
            await Db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Неможливо видалити: запис використовується в інших даних");
        }
        return NoContent();
    }
}
