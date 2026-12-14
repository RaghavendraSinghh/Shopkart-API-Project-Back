using System.Security.Claims;

namespace ShopApi.Controllers;

public record OrderLine(int ProductId, [Range(1, 1000)] int Quantity);
public record CreateOrderDto([Required, MinLength(1)] List<OrderLine> Items, string? CouponCode);

[ApiController, Route("api/orders"), Authorize]
public class OrdersController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Admin sab orders dekhta hai, User sirf apne
    private IQueryable<Order> Visible() =>
        db.Orders.Include(o => o.Items).Where(o => User.IsInRole("Admin") || o.UserId == UserId);

    [HttpGet]
    public async Task<List<Order>> GetAll() => await Visible().AsNoTracking().OrderByDescending(o => o.Id).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id) =>
        await Visible().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id) is { } order ? order : NotFound();

    [HttpPost]
    public async Task<ActionResult<Order>> Create(CreateOrderDto dto)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var order = new Order { UserId = UserId };

        foreach (var line in dto.Items)
        {
            // Atomic stock update, taaki overselling na ho
            var updated = await db.Products.Where(p => p.Id == line.ProductId && p.Stock >= line.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - line.Quantity));
            if (updated == 0)
                return BadRequest(new { message = $"Product {line.ProductId} not found or out of stock" });

            var price = await db.Products.Where(p => p.Id == line.ProductId).Select(p => p.Price).SingleAsync();
            order.Items.Add(new OrderItem { ProductId = line.ProductId, Quantity = line.Quantity, UnitPrice = price });
        }

        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        if (!string.IsNullOrWhiteSpace(dto.CouponCode))
        {
            var coupon = await db.Coupons.FirstOrDefaultAsync(c =>
                c.Code == dto.CouponCode && c.IsActive && c.ExpiresAt > DateTime.UtcNow);
            if (coupon is null) return BadRequest(new { message = "Invalid or expired coupon" });
            order.Total = Math.Round(order.Total * (100 - coupon.DiscountPercent) / 100, 2);
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPatch("{id:int}/status"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery, Required, AllowedValues("Shipped", "Delivered")] string status)
    {
        if (await db.Orders.FindAsync(id) is not { } order) return NotFound();
        var valid = (order.Status, status) is ("Pending", "Shipped") or ("Shipped", "Delivered");
        if (!valid) return BadRequest(new { message = $"Cannot change {order.Status} to {status}" });
        order.Status = status;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await Visible().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        await using var tx = await db.Database.BeginTransactionAsync();
        var changed = await db.Orders.Where(o => o.Id == id && o.Status == "Pending")
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, "Cancelled"));
        if (changed == 0) return BadRequest(new { message = "Only pending orders can be cancelled" });

        foreach (var item in order.Items)
            await db.Products.Where(p => p.Id == item.ProductId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + item.Quantity));

        await tx.CommitAsync();
        return NoContent();
    }
}
