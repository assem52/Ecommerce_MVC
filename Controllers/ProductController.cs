using Ecommerce.Data;
using Ecommerce.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;

namespace Ecommerce.Controllers;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _hostingEnvironment;

    public ProductController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment)
    {
        _context = context;
        _hostingEnvironment = hostingEnvironment;
    }

    public IActionResult Index()
    {
        var products = _context.Products.Include(p => p.Category).OrderByDescending(p => p.Price).ToList();
        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    
public IActionResult Create()
{
    var categories = _context.Categories.ToList();
    // must use select list to bind categories to the view in the dropdown
    ViewBag.Categories = new SelectList(categories, "Id", "Name");
        
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Product product, IFormFile imageFile)
{
    if (ModelState.IsValid)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                // Create folder path
                var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images");

                // Ensure folder exists
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                // Create unique filename to avoid overwrites
                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);

                // Full file path
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save file to wwwroot/images
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(fileStream);
                }

                // Save relative path in product
                product.imagePath = "/images/" + uniqueFileName;
            }

            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        
    // Rebuild categories if model state fails
    ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
    return View(product);
}

    public IActionResult Edit(int id)
{
    var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
    if (product == null)
    {
        return NotFound();
    }

    ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", product.CategoryId);
    return View(product);
}

[HttpPost]
[HttpPost]
[HttpPost]
public IActionResult Edit(Product product, IFormFile imageFile)
{
    if (ModelState.IsValid)
    {
        var existingProduct = _context.Products.AsNoTracking()
            .FirstOrDefault(p => p.Id == product.Id);

        if (existingProduct == null)
        {
            return NotFound();
        }

        // If a new image is uploaded
        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Path.GetFileName(imageFile.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            product.imagePath = "/images/" + fileName;
        }
        else
        {
            // Keep old image path if no new image is uploaded
            product.imagePath = existingProduct.imagePath;
        }

        _context.Products.Update(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
    var categories = _context.Categories.ToList();
    ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
    return View(product);
}



    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
