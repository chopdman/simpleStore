using SimpleStore.DAL;
using SimpleStore.Models;
 
namespace SimpleStore.BLL;
 
public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
 
    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }
 
    public List<Product> GetAll() => _repo.GetAll();

    public Product? GetById(int id)=> _repo.GetById(id);
 
    public void Create(Product product)
    {
        if (product.Price <= 0)
            throw new Exception("Price must be positive.");
 
        _repo.Add(product);
    }
 
    public void Update(Product product)
    {
        if (product.Price <= 0)
            throw new Exception("Price must be positive.");
 
        _repo.Update(product);
    }
 
    public void Delete(int id) => _repo.Delete(id);
 
    public int TotalProducts() => _repo.GetTotalCount();
}