using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;

namespace Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Default/original route: SQL Server (ConnectionStrings:CandidateContext).
            // Demo route (run.bat): Database:Provider=Sqlite creates a local
            // innovamedix-demo.db file so the site runs with no SQL Server setup.
            var provider = builder.Configuration["Database:Provider"] ?? "SqlServer";
            builder.Services.AddDbContext<CandidateContext>(options =>
            {
                if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
                    options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite")
                        ?? "Data Source=innovamedix-demo.db");
                else
                    options.UseSqlServer(builder.Configuration.GetConnectionString("CandidateContext")
                        ?? throw new InvalidOperationException("Connection string 'CandidateContext' not found."));
            });

            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<EmailService>();
            builder.Services.AddScoped<PharmaAssistantService>();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
                SeedDemoData(app);

            if (!app.Environment.IsDevelopment())
                app.UseExceptionHandler("/Home/Error");

            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();
            app.MapControllerRoute(name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.Run();
        }

        // Demo-only seed (SQLite route). Clearly labelled sample catalog so the
        // public catalog, assistant and admin panel can be verified immediately.
        // The demo admin password comes from Demo:AdminPassword (run.bat sets a
        // local-only value); change it before any real deployment.
        private static void SeedDemoData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CandidateContext>();
            db.Database.EnsureCreated();

            if (!db.Categories.Any())
            {
                var tablets = new Category { Name = "Tablet Manufacturing", Products = new List<Product>() };
                var capsules = new Category { Name = "Capsule Encapsulation", Products = new List<Product>() };
                var liquids = new Category { Name = "Liquid Filling", Products = new List<Product>() };
                db.Categories.AddRange(tablets, capsules, liquids);
                db.SaveChanges();
                db.Products.AddRange(
                    new Product { Name = "Demo Tablet Line", Description = "Sample catalog entry: tablet manufacturing capability. Replace with real products in the admin panel.", Image = "/project/assets/img/health/tablet.jpeg", CategoryId = tablets.Id, Categories = tablets },
                    new Product { Name = "Demo Capsule Line", Description = "Sample catalog entry: capsule encapsulation capability. Replace with real products in the admin panel.", Image = "/project/assets/img/health/capsule_manufacturing.webp", CategoryId = capsules.Id, Categories = capsules },
                    new Product { Name = "Demo Liquid Filling Line", Description = "Sample catalog entry: liquid filling capability. Replace with real products in the admin panel.", Image = "/project/assets/img/health/oil-filling-image.jpg", CategoryId = liquids.Id, Categories = liquids });
                db.SaveChanges();
            }

            var adminEmail = app.Configuration["Demo:AdminEmail"] ?? "admin@innovamedix.local";
            if (!db.AdminLogins.Any(a => a.Email == adminEmail))
            {
                db.AdminLogins.Add(new AdminLogin
                {
                    Name = "Demo Admin", Email = adminEmail, Phone = "03000000000",
                    Password = app.Configuration["Demo:AdminPassword"] ?? "admin123",
                    Address = "Local demo", Role = "admin", CreatedAt = DateTime.Now
                });
                db.SaveChanges();
            }
        }
    }
}
