using Microsoft.AspNetCore.Mvc;
using dotnet_trendyol.Models;

namespace dotnet_trendyol.Controllers;

public class HomeController : BaseController
{
    public HomeController(DataContext context) : base(context){}
    
    public ActionResult Index()
    {
        var productsIsActive = _context.Products.Where(p => p.IsActive).ToList();
        return View(productsIsActive); 
    }
}