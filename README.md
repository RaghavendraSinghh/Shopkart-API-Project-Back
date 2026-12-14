# Shop API (.NET 10)

## Run
    dotnet restore
    dotnet run
Swagger: http://localhost:5080/swagger   (.NET 10 SDK chahiye; SQLite DB apne aap banta hai)

## Swagger me test
1. POST /api/auth/login  -> {"username":"admin","password":"Admin@123"}
2. Response ka token copy karein, upar "Authorize" button me paste karein (bina "Bearer")
3. POST /api/orders -> {"items":[{"productId":1,"quantity":2}]}

## Endpoints
- Auth: register, login, me
- Products, Categories, Reviews: GET (login), POST/PUT/DELETE (Admin)
- Suppliers, Warehouses, Customers, Addresses, Coupons, Payments: sirf Admin
- Orders: list, get, create, cancel (User apne), status update (Admin)

Production se pehle Jwt:Key aur admin password badlein.
SQL Server chahiye to Microsoft.EntityFrameworkCore.SqlServer package lagayein aur UseSqlite ko UseSqlServer karein.
