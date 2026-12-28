using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_trendyol.Areas.Admin.Controllers;

public class HomeController : BaseController
{
    public HomeController(DataContext context) : base(context){}
    
    public IActionResult Index()
    {
        return View();
    }
}
