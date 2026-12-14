namespace ShopApi.Controllers;

[Route("api/products")]
public class ProductsController(AppDbContext db) : CrudController<Product>(db);

[Route("api/categories")]
public class CategoriesController(AppDbContext db) : CrudController<Category>(db);

[Route("api/reviews")]
public class ReviewsController(AppDbContext db) : CrudController<Review>(db);

// Neeche wale modules sensitive hain: sirf Admin
[Route("api/suppliers"), Authorize(Roles = "Admin")]
public class SuppliersController(AppDbContext db) : CrudController<Supplier>(db);

[Route("api/warehouses"), Authorize(Roles = "Admin")]
public class WarehousesController(AppDbContext db) : CrudController<Warehouse>(db);

[Route("api/customers"), Authorize(Roles = "Admin")]
public class CustomersController(AppDbContext db) : CrudController<Customer>(db);

[Route("api/addresses"), Authorize(Roles = "Admin")]
public class AddressesController(AppDbContext db) : CrudController<Address>(db);

[Route("api/coupons"), Authorize(Roles = "Admin")]
public class CouponsController(AppDbContext db) : CrudController<Coupon>(db);

[Route("api/payments"), Authorize(Roles = "Admin")]
public class PaymentsController(AppDbContext db) : CrudController<Payment>(db);
