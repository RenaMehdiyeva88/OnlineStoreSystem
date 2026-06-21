using OnlineStoreSystem.DAL.Entities;

namespace OnlineStoreSystem.DAL.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Ensure database created
        await db.Database.EnsureCreatedAsync();

        if (!db.Products.Any())
        {
            db.Products.AddRange(new[]
            {
                new Product { Name = "Laptop", Price = 1200.00m, StockQuantity = 50 },
                new Product { Name = "Mouse", Price = 25.99m, StockQuantity = 200 },
                new Product { Name = "Keyboard", Price = 75.50m, StockQuantity = 150 },
                new Product { Name = "Monitor", Price = 350.00m, StockQuantity = 30 },
                new Product { Name = "Headphones", Price = 89.99m, StockQuantity = 80 }
            });
            await db.SaveChangesAsync();
        }
    }
}
