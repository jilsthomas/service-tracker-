using Microsoft.EntityFrameworkCore;
using HelpdeskModule.Data;
using HelpdeskModule.Models;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Set EPPlus license context
ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // For non-commercial use

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();

// Configure session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Seed hardcoded users
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated(); // Ensure the database and tables are created

    try
    {
        // Begin a transaction to ensure IDENTITY_INSERT persists
        using (var transaction = context.Database.BeginTransaction())
        {
            // Check if any of the users already exist to avoid duplicates
            if (!context.Employees.Any(e => e.EmployeeID == 150000))
            {
                Console.WriteLine("Seeding users with IDENTITY_INSERT...");

                // Enable IDENTITY_INSERT with schema-qualified table name
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Employees_registration ON");

                // Seed Admin
                var admin = new EmployeeRegistration
                {
                    EmployeeID = 150000,
                    Name = "Admin User",
                    Role = "Admin",
                    Password = "Admin@123" // Will be hashed
                };
                admin.HashPassword(); // Hash the password using the existing method
                context.Employees.Add(admin);
                Console.WriteLine("Added Admin user (150000)");

                // Seed Helpdesk
                if (!context.Employees.Any(e => e.EmployeeID == 150001))
                {
                    var helpdesk = new EmployeeRegistration
                    {
                        EmployeeID = 150001,
                        Name = "Helpdesk User",
                        Role = "Helpdesk",
                        Password = "Admin@123" // Will be hashed
                    };
                    helpdesk.HashPassword();
                    context.Employees.Add(helpdesk);
                    Console.WriteLine("Added Helpdesk user (150001)");
                }

                // Seed Employee
                if (!context.Employees.Any(e => e.EmployeeID == 150002))
                {
                    var employee = new EmployeeRegistration
                    {
                        EmployeeID = 150002,
                        Name = "Employee User",
                        Role = "Employee",
                        Password = "Admin@123" // Will be hashed
                    };
                    employee.HashPassword();
                    context.Employees.Add(employee);
                    Console.WriteLine("Added Employee user (150002)");
                }

                // Save changes within the transaction
                context.SaveChanges();
                Console.WriteLine("Changes saved successfully.");

                // Disable IDENTITY_INSERT
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Employees_registration OFF");
                Console.WriteLine("IDENTITY_INSERT turned OFF.");

                // Commit the transaction
                transaction.Commit();
                Console.WriteLine("Transaction committed.");
            }
            else
            {
                Console.WriteLine("Admin user (150000) already exists, skipping seeding.");
            }
        }
    }
    catch (Exception ex)
    {
        // Log the error with details
        Console.WriteLine($"Seeding failed: {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
        }
        // Ensure IDENTITY_INSERT is turned off in case of failure
        
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // Handle errors in production with custom error page
    app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
    app.UseExceptionHandler("/Home/Error/500");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();