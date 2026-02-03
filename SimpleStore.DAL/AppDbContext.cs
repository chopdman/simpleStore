using Microsoft.EntityFrameworkCore;
using SimpleStore.Models;
 
namespace SimpleStore.DAL;
 
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
 
    public DbSet<Product> Products => Set<Product>();
}