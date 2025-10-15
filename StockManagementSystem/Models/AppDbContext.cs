using Microsoft.EntityFrameworkCore;

namespace StockManagementSystem.Models
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) { }
        public DbSet<Peripheral>peripherals { get; set; }
    }
}
