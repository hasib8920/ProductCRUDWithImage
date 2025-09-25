using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCRUDWithImage.Data;
using ProductCRUDWithImage.Models;
[Authorize]
public class ProductCategoryController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductCategoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var data = _context.ProductCategories.ToList();
        return View(data);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(ProductCategory category)
    {
        _context.ProductCategories.Add(category);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var category = _context.ProductCategories.Find(id);
        return View(category);
    }

    [HttpPost]
    public IActionResult Edit(ProductCategory category)
    {
        _context.ProductCategories.Update(category);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var category = _context.ProductCategories.Find(id);
        return View(category);
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var category = _context.ProductCategories.Find(id);
        _context.ProductCategories.Remove(category);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var category = _context.ProductCategories.FirstOrDefault(c => c.Id == id);
        return View(category);
    }
}
