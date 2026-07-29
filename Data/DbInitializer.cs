using IMS.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using IMS.Data.Models;

namespace IMS.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await dbContext.Database.MigrateAsync();

        // Deploy the stored procedure for reporting
        await dbContext.Database.ExecuteSqlRawAsync(@"
            CREATE OR ALTER PROCEDURE dbo.sp_GetSupplierOrderReport
            AS
            BEGIN
                SET NOCOUNT ON;
                SELECT
                    s.SupplierName,
                    COALESCE(SUM(oi.Quantity), 0) AS TotalQuantityOrdered,
                    COALESCE(SUM(oi.TotalPrice), 0) AS TotalOrderValue
                FROM Suppliers AS s
                LEFT JOIN Products AS p ON p.SupplierId = s.SupplierId
                LEFT JOIN OrderItems AS oi ON oi.ProductId = p.ProductId
                GROUP BY s.SupplierName
                ORDER BY s.SupplierName;
            END;");

        //ensure role exists
        if (!await dbContext.Roles.AnyAsync())
        {
            var roles = new[]
            {
                    new Role{ Name = RoleName.PlatformAdmin },
                    new Role{ Name = RoleName.Owner },
                    new Role{ Name = RoleName.HR },
                    new Role{ Name = RoleName.AdminStaff },
                    new Role{ Name = RoleName.OperatorStaff },
                    new Role{ Name = RoleName.ViewerStaff }
                };
            await dbContext.Roles.AddRangeAsync(roles); //tracking by Ef core
            await dbContext.SaveChangesAsync();
        }

        //if (!await dbContext.Users.AnyAsync()) //only seed users if users table is empty (one user per role)
        //{

        //    var ownerR = await dbContext.Roles.SingleAsync(role => role.Name == RoleName.Owner);
        //    var hrR = await dbContext.Roles.SingleAsync(role => role.Name == RoleName.HR);
        //    var adminStaffR = await dbContext.Roles.SingleAsync(role => role.Name == RoleName.AdminStaff);
        //    var operatorStaffR = await dbContext.Roles.SingleAsync(role => role.Name == RoleName.OperatorStaff);
        //    var viewerStaffR = await dbContext.Roles.SingleAsync(role => role.Name == RoleName.ViewerStaff);

        //    var owner = new User
        //    {
        //        FirstName = "GoDamm",
        //        LastName = "Warehouse",
        //        Dob = new DateOnly(1990, 3, 15),
        //        Gender = "Male",
        //        Address = "HeadQuarters",
        //        Phone = "+10000000001",
        //        Email = "godamm.warehouse@gmail.com",
        //        RoleId = ownerR.RoleId,
        //        CreatedAt = DateTime.UtcNow
        //    };
        //    owner.Password = passwordHasher.HashPassword(owner, "GoDamm@1097");

        //    var hr = new User
        //    {
        //        FirstName = "Surabhi",
        //        LastName = "Dash",
        //        Dob = new DateOnly(1995, 7, 22),
        //        Gender = "Female",
        //        Address = "Patia",
        //        Phone = "+10000000002",
        //        Email = "Hr@ims.local",
        //        RoleId = hrR.RoleId,
        //        CreatedAt = DateTime.UtcNow
        //    };
        //    hr.Password = passwordHasher.HashPassword(hr, "Hr@123");

        //    var adminstaff = new User
        //    {
        //        FirstName = "Raj",
        //        LastName = "Kumar",
        //        Dob = new DateOnly(2000, 12, 04),
        //        Gender = "Male",
        //        Address = "Kolkata",
        //        Phone = "+10000000003",
        //        Email = "Adminstaff@ims.local",
        //        RoleId = adminStaffR.RoleId,
        //        CreatedAt = DateTime.UtcNow
        //    };
        //    adminstaff.Password = passwordHasher.HashPassword(adminstaff, "AdminStaff@123");

        //    var operatorstaff = new User
        //    {
        //        FirstName = "Priya",
        //        LastName = "Patel",
        //        Dob = new DateOnly(2001, 03, 04),
        //        Gender = "Female",
        //        Address = "Gujrat",
        //        Phone = "+10000000004",
        //        Email = "Operatorstaff@ims.local",
        //        RoleId = operatorStaffR.RoleId,
        //        CreatedAt = DateTime.UtcNow
        //    };
        //    operatorstaff.Password = passwordHasher.HashPassword(operatorstaff, "OperatorStaff@123");

        //    var viewerstaff = new User
        //    {
        //        FirstName = "Ankit",
        //        LastName = "Singh",
        //        Dob = new DateOnly(2002, 07, 27),
        //        Gender = "Male",
        //        Address = "Delhi",
        //        Phone = "+10000000005",
        //        Email = "Viewerstaff@ims.local",
        //        RoleId = viewerStaffR.RoleId,
        //        CreatedAt = DateTime.UtcNow
        //    };
        //    viewerstaff.Password = passwordHasher.HashPassword(viewerstaff, "ViewerStaff@123");


        //    await dbContext.Users.AddRangeAsync(owner, hr, adminstaff, operatorstaff, viewerstaff);
        //    await dbContext.SaveChangesAsync();
        //}

        if(!await dbContext.Users.AnyAsync(u => u.Role!.Name == RoleName.PlatformAdmin))
        {
            var platformAdminR = await dbContext.Roles.SingleAsync(r => r.Name == RoleName.PlatformAdmin);
            var platformAdmin = new User
            {
                FirstName = "System",
                LastName = "Administrator",
                Dob = new DateOnly(1990,1,1),
                Gender = "Male",
                Address = "Chennai",
                Phone = "+10000000000",
                Email = "godamm.warehouse@gmail.com",
                RoleId = platformAdminR.RoleId,
                TenantId = null
            };
            platformAdmin.Password = passwordHasher.HashPassword(platformAdmin, "GoDamm@1097");

            await dbContext.AddAsync(platformAdmin);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Suppliers.AnyAsync())
        {
            var suppliers = new[]
            {
                new Supplier { SupplierName = "Northwind Supplies", ContactPerson = "Alice Carter", Phone = "+12025550101", Email = "sales@northwind.com", Address = "New York" },
                new Supplier { SupplierName = "Contoso Wholesale", ContactPerson = "Bob Martin", Phone = "+12025550102", Email = "contact@contoso.com", Address = "Chicago" }
            };

            await dbContext.Suppliers.AddRangeAsync(suppliers);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Products.AnyAsync())
        {
            var supplierId1 = await dbContext.Suppliers.Select(supplier => supplier.SupplierId).OrderBy(id => id).FirstAsync();
            var supplierId2 = await dbContext.Suppliers.Select(supplier => supplier.SupplierId).OrderByDescending(id => id).FirstAsync();

            var products = new[]
            {
                new Product { ProductName = "Laptop", Description = "Business laptop", Price = 850.00m, QuantityInStock = 20, SupplierId = supplierId1, CreatedAt = DateTime.UtcNow },
                new Product { ProductName = "Mouse", Description = "Wireless mouse", Price = 25.00m, QuantityInStock = 150, SupplierId = supplierId1, CreatedAt = DateTime.UtcNow },
                new Product { ProductName = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m, QuantityInStock = 80, SupplierId = supplierId2, CreatedAt = DateTime.UtcNow }
            };

            await dbContext.Products.AddRangeAsync(products);
            await dbContext.SaveChangesAsync();
        }
    }
}

