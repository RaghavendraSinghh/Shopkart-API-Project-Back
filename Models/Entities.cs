namespace ShopApi.Models;

public abstract class Entity { public int Id { get; set; } }

public class User : Entity
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
}

public class Category : Entity
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    public string? Description { get; set; }
}

public class Supplier : Entity
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [EmailAddress] public string? Email { get; set; }
    public string? Phone { get; set; }
}

public class Warehouse : Entity
{
    [Required] public string Name { get; set; } = "";
    [Required] public string City { get; set; } = "";
}

public class Product : Entity
{
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [Range(0.01, 10_000_000)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int Stock { get; set; }
    public int CategoryId { get; set; }
    public int SupplierId { get; set; }
}

public class Customer : Entity
{
    [Required] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string? Phone { get; set; }
}

public class Address : Entity
{
    public int CustomerId { get; set; }
    [Required] public string Line1 { get; set; } = "";
    [Required] public string City { get; set; } = "";
    [Required] public string PinCode { get; set; } = "";
}

public class Review : Entity
{
    public int ProductId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    public string? Comment { get; set; }
}

public class Coupon : Entity
{
    [Required] public string Code { get; set; } = "";
    [Range(1, 90)] public int DiscountPercent { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Payment : Entity
{
    public int OrderId { get; set; }
    [Range(0.01, 100_000_000)] public decimal Amount { get; set; }
    [Required] public string Method { get; set; } = "UPI";
    public string Status { get; set; } = "Pending";
}

public class Order : Entity
{
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    public decimal Total { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem : Entity
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
