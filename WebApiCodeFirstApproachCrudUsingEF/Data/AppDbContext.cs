using Microsoft.EntityFrameworkCore;
using WebApiCodeFirstApproachCrudUsingEF.Models;

namespace WebApiCodeFirstApproachCrudUsingEF.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}
