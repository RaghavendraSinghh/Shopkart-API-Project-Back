namespace ShopApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Username).IsUnique();
        b.Entity<Coupon>().HasIndex(c => c.Code).IsUnique();

        b.Entity<Product>().HasOne<Category>().WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Product>().HasOne<Supplier>().WithMany().HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Address>().HasOne<Customer>().WithMany().HasForeignKey(a => a.CustomerId);
        b.Entity<Review>().HasOne<Product>().WithMany().HasForeignKey(r => r.ProductId);
        b.Entity<Payment>().HasOne<Order>().WithMany().HasForeignKey(p => p.OrderId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Order>().HasOne<User>().WithMany().HasForeignKey(o => o.UserId);
        b.Entity<Order>().HasMany(o => o.Items).WithOne().HasForeignKey(i => i.OrderId);
        b.Entity<OrderItem>().HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Category>().HasData(new Category { Id = 1, Name = "Electronics" });
        b.Entity<Supplier>().HasData(new Supplier { Id = 1, Name = "Default Supplier" });
        b.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 55000, Stock = 10, CategoryId = 1, SupplierId = 1 },
            new Product { Id = 2, Name = "Mouse", Price = 500, Stock = 100, CategoryId = 1, SupplierId = 1 });
    }
}
