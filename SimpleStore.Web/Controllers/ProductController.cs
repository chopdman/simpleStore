using Microsoft.AspNetCore.Mvc;
using SimpleStore.BLL;
using SimpleStore.Models;
 
namespace SimpleStore.Web.Controllers;
 
public class ProductController : Controller
{
    private readonly IProductService _service;
 
    public ProductController(IProductService service)
    {
        _service = service;
    }
 
    public IActionResult Index()
    {
        ViewBag.Total = _service.TotalProducts();
        return View(_service.GetAll());
    }
 
    public IActionResult Create() => View();
 
    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);
 
        _service.Create(product);
        return RedirectToAction(nameof(Index));
    }
 
    public IActionResult Edit(int id)
    {
        var p = _service.GetAll().First(x => x.Id == id);
        return View(p);
    }
 
    [HttpPost]
    public IActionResult Edit(Product product)
    {
        _service.Update(product);
        return RedirectToAction(nameof(Index));
    }
 

 public IActionResult Delete(int id)
{
    var product = _service.GetById(id);
    if (product == null) return NotFound();
    return View(product);
}

// POST: Product/Delete/5
[HttpPost, ActionName("Delete")]
public IActionResult DeleteConfirmed(int id)
{
    _service.Delete(id);
    return RedirectToAction(nameof(Index));
}

}