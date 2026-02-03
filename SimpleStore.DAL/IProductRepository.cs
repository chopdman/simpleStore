using SimpleStore.Models;
 
namespace SimpleStore.DAL;
 
public interface IProductRepository
{
    List<Product> GetAll();
    Product? GetById(int id);
    void Add(Product product);
    void Update(Product product);
    void Delete(int id);
    int GetTotalCount(); // ADO.NET
}