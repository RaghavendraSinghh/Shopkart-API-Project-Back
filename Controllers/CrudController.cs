namespace ShopApi.Controllers;

// Common CRUD: 5 endpoints har module ko yahin se milte hain
[ApiController]
[Authorize]
public abstract class CrudController<T>(AppDbContext db) : ControllerBase where T : Entity
{
    [HttpGet]
    public async Task<ActionResult<List<T>>> GetAll([Range(1, 100000)] int page = 1, [Range(1, 100)] int pageSize = 10) =>
        await db.Set<T>().AsNoTracking().OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<T>> GetById(int id) =>
        await db.Set<T>().FindAsync(id) is { } item ? item : NotFound();

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<ActionResult<T>> Create(T item)
    {
        item.Id = 0;
        db.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, T item)
    {
        if (!await db.Set<T>().AnyAsync(x => x.Id == id)) return NotFound();
        item.Id = id;
        db.Update(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Set<T>().FindAsync(id) is not { } item) return NotFound();
        db.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
