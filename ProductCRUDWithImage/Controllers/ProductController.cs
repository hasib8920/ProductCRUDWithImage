using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductCRUDWithImage.Data;
using ProductCRUDWithImage.Models;

[Authorize]
public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public IActionResult Index()
    {
        var products = _context.Products.Include(p => p.ProductCategory).ToList();
        return View(products);
    }

    public IActionResult Create()
    {
        ViewBag.CategoryList = new SelectList(_context.ProductCategories, "Id", "ProductCategoryName");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product, IFormFile ImageFile)
    {
        if (ImageFile != null)
        {
            string wwwRootPath = _env.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
            string path = Path.Combine(wwwRootPath + "/images/", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }

            product.Image = fileName;
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);
        ViewBag.CategoryList = new SelectList(_context.ProductCategories, "Id", "ProductCategoryName", product?.ProductCategoryId);
        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Product product, IFormFile? ImageFile)
    {
        if (ImageFile != null)
        {
            string wwwRootPath = _env.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
            string path = Path.Combine(wwwRootPath + "/images/", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }

            product.Image = fileName;
        }

        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var product = _context.Products.Include(p => p.ProductCategory).FirstOrDefault(p => p.Id == id);
        return View(product);
    }

    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var product = _context.Products.Find(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}
