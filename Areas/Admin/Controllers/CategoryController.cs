using dotnet_trendyol.Areas.Admin.Models;
using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_trendyol.Areas.Admin.Controllers;

public class CategoryController : BaseController
{
    public CategoryController(DataContext context) : base(context){}

    public IActionResult Index()
    {
        var categorys = _context.Categorys
            .Select(c => new CategoryGetModel
            {
                Id = c.Id,
                Name = c.Name,
                Url = c.Url,
                ProductCount = c.Products.Count(),
            }).ToList();
        return View(categorys);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(CategoryCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var entity = new Category
            {
                Name = model.Name,
                Url = model.Url
            };
            _context.Categorys.Add(entity);
            _context.SaveChanges();

            TempData["Mesaj"] = $"{entity.Name} Kategorisi Eklendi";

            return RedirectToAction("Index");
        }
        return View(model);
    }
        

    public IActionResult Edit(int id)
    {
        var entity = _context.Categorys.Select(i => new CategoryEditModel
        {
            Id = i.Id,
            Name = i.Name,
            Url = i.Url,
        }).FirstOrDefault(c => c.Id == id);
        
        return View(entity);
    }

    [HttpPost]
    public IActionResult Edit(int id, CategoryEditModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var entity = _context.Categorys.FirstOrDefault(i => i.Id == model.Id);

        if (entity != null)
        {
            entity.Name = model.Name;
            entity.Url = model.Url;

            _context.SaveChanges();

            TempData["Mesaj"] = $"{entity.Name} Kategorisi Güncellendi";

            return RedirectToAction("Index");
        }

        return View(model);
    }

    public IActionResult Delete(int id)
    {
        var category = _context.Categorys.Include(c => c.Products).FirstOrDefault(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var entity = _context.Categorys.Include(c => c.Products).FirstOrDefault(c => c.Id == id);

        if (entity != null)
        {
            _context.Categorys.Remove(entity);
            _context.SaveChanges();

            TempData["Mesaj"] = $"'{entity.Name}' Kategorisi Başarıyla Silindi";
        }

        return RedirectToAction("Index");
    }
}
