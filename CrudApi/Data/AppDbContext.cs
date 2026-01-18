
using Microsoft.EntityFrameworkCore;
using CrudApi.Models;
namespace CrudApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet for Employees table
        public DbSet<Employee> Employees { get; set; }
    }
}
