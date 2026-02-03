using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SimpleStore.Models;
 
namespace SimpleStore.DAL;
 
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    private readonly string? _connectionString;
 
    public ProductRepository(AppDbContext context)
    {
        _context = context;
        _connectionString = context.Database.GetConnectionString();
    }
 
    public List<Product> GetAll() => _context.Products.ToList();
 
    public Product? GetById(int id) => _context.Products.Find(id);
 
    public void Add(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
    }
 
    public void Update(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
    }
 
    public void Delete(int id)
    {
        var p = GetById(id);
        if (p != null)
        {
            _context.Products.Remove(p);
            _context.SaveChanges();
        }
    }
 
    // 🔥 ADO.NET (Hybrid Access)
    public int GetTotalCount()
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM Products", conn);
        conn.Open();
        return (int)cmd.ExecuteScalar();
    }
}