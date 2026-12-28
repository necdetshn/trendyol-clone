using dotnet_trendyol.Areas.Admin.Models;
using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace dotnet_trendyol.Areas.Admin.Controllers;

public class ProductController : BaseController
{
    public ProductController(DataContext context) : base(context){}
    
    public IActionResult Index(string? url)
    {
        var products = _context.Products
            .Where(p => string.IsNullOrEmpty(url) || p.Category.Url == url)
            .Select(p => new ProductGetModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Image = p.Image,
                IsActive = p.IsActive,
                CategoryName = p.Category.Name
            }).ToList();

        ViewBag.Categories = _context.Categorys.ToList();
        ViewBag.SelectedUrl = url;

        return View(products);
    }

    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.Categorys.ToList(), "Id", "Name");        
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateModel model)
    {
        
        if (ModelState.IsValid)
        {
            string? fileName = null;

        if (model.Image != null)
        {
            var extension = Path.GetExtension(model.Image.FileName).ToLower();
            fileName = Path.GetRandomFileName() + extension;
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.Image.CopyToAsync(stream);
            }
        }

        var entity = new Product
        {
            Name = model.Name,
            Explanation = model.Explanation,
            Price = model.Price,
            CategoryId = model.CategoryId,
            IsActive = model.IsActive,
            Image = fileName
        };

        _context.Products.Add(entity);
        _context.SaveChanges();

        TempData["Mesaj"] = $"{entity.Name} Ürünü Eklendi";

        return RedirectToAction("Index");
        }

        ViewBag.Categories = new SelectList(_context.Categorys.ToList(), "Id", "Name");
        return View(model);
    }

    public IActionResult Edit(int id)
    {   
        var entity = _context.Products.Select(i => new ProductEditModel
        {
            Id = i.Id,
            Name = i.Name,
            Explanation = i.Explanation,
            Price = i.Price,
            CategoryId = i.CategoryId,
            IsActive = i.IsActive,
            ImageName = i.Image
        }).FirstOrDefault(c => c.Id == id);

        ViewBag.Categories = new SelectList(_context.Categorys.ToList(), "Id", "Name");
        
        return View(entity);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProductEditModel model)
    {
        if (ModelState.IsValid)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var entity = _context.Products.FirstOrDefault(i => i.Id == model.Id);

            if (entity != null)
            {

                if (model.ImageFile != null)
                {
                    var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();
                    var fileName = Path.GetRandomFileName() + extension;
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }

                    entity.Image = fileName;
                }
                entity.Name = model.Name;
                entity.Explanation = model.Explanation;
                entity.Price = model.Price;
                entity.CategoryId = model.CategoryId;
                entity.IsActive = model.IsActive;

                _context.SaveChanges();

                TempData["Mesaj"] = $"{entity.Name} Ürünü Güncellendi";

                return RedirectToAction("Index");
            }
        
        }

        ViewBag.Categories = new SelectList(_context.Categorys.ToList(), "Id", "Name");
        return View(model);
    }

    public IActionResult Delete(int id)
    {
        var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var entity = _context.Products.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
            // Varsa fiziksel görsel dosyasını diskten sil
            if (!string.IsNullOrEmpty(entity.Image))
            {
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", entity.Image);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Products.Remove(entity);
            _context.SaveChanges();

            TempData["Mesaj"] = $"{entity.Name} Ürünü Başarıyla Silindi";
        }

        return RedirectToAction("Index");
    }
}