using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WebApplicationProductos.Models;

namespace WebApplicationProductos.Database
{
    public class AppDbContext: DbContext
    {
        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Seller> Sellers { get; set; } = default!;
        public DbSet<Buyer> Buyers { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            try 
            {
                var dbCreator = Database.GetService<IDatabaseCreator>() as RelationalDatabaseCreator;
                if (dbCreator != null && !dbCreator.CanConnect())
                {
                    dbCreator.Create();
                    dbCreator.CreateTables();
                }
            }
            catch (Exception ex)
            {
                // Log the exception (you can use any logging framework you prefer)
                Console.WriteLine($"An error occurred while creating the database: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }

    }
}
