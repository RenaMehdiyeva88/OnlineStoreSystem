using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;
using System.Text.Json;

namespace OnlineStoreSystem.DAL.Data
{
    // Design-time factory for EF Core tools. EF will use this to create the DbContext when running
    // migrations if it cannot build the application's host.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<AppDbContext>();

            // Try to read the connection string from the UI project's appsettings.json (relative path)
            var uiPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "OnlineStoreSystem.AppUI");
            var appSettingsPath = Path.Combine(uiPath, "appsettings.json");
            string? connectionString = null;

            if (File.Exists(appSettingsPath))
            {
                // Parse appsettings.json manually to avoid adding configuration package references
                var json = File.ReadAllText(appSettingsPath);
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs)
                        && cs.TryGetProperty("DefaultConnection", out var dc))
                    {
                        connectionString = dc.GetString();
                    }
                }
                catch
                {
                    // ignore and fallback
                }
            }

            // Fallback connection string (update if you use a different server)
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=OnlineStoreDb;Trusted_Connection=True;";
            }

            builder.UseSqlServer(connectionString);
            return new AppDbContext(builder.Options);
        }
    }
}
