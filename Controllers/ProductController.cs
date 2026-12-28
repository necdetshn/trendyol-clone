using dotnet_trendyol.Areas.Admin.Models;
using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_trendyol.Controllers
{
    public class ProductController : BaseController
    {
        public ProductController(DataContext context) : base(context){}

        [Route("Product/{url?}")]
        public ActionResult Index(string? q, string? url)
        {
            var productsQ = _context.Products.Include(c => c.Category).Where(p => p.IsActive);
            if (!string.IsNullOrWhiteSpace(q))
            {
                productsQ = productsQ.Where(i => i.Name.ToLower().Contains(q.Trim().ToLower()));
                ViewBag.SelectedQ = q;
            }
            if (!string.IsNullOrWhiteSpace(url))
            {
                productsQ = productsQ.Where(i => i.Category.Url == url); 
                ViewBag.SelectedUrl = url;
            }
            return View(productsQ.ToList());
        }


        public ActionResult Details(int id)
        {
            var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            return View(product);
        }
    }
}