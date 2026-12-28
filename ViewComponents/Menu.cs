using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_trendyol.ViewComponents;

public class Menu : ViewComponent
{
    private readonly DataContext _context;
        public Menu(DataContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            return View(_context.Categorys.ToList());
        }
}