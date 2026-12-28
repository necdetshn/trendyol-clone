using dotnet_trendyol.Models;
using dotnet_trendyol.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_trendyol.Controllers;

public class CartController : BaseController
{
    private readonly UserManager<User> _userManager;

    public CartController(UserManager<User> userManager, DataContext context) : base(context)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var cart = await _context.Carts
            .Include(p => p.Product)
            .Where(c => c.CustomerId == user.Id)
            .AsNoTracking()
            .ToListAsync();

        return View(cart);
    }

    public async Task<IActionResult> AddToCart(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var existingCartItem = await _context.Carts
            .FirstOrDefaultAsync(c => c.CustomerId == user.Id && c.ProductId == id);

        if (existingCartItem != null)
        {
            existingCartItem.Quantity++;
        }
        else
        {
            var newCartItem = new Cart
            {
                CustomerId = user.Id,
                ProductId = id,
                Quantity = 1
            };
            _context.Carts.Add(newCartItem);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var item = await _context.Carts
            .FirstOrDefaultAsync(c => c.Id == id && c.CustomerId == user.Id);

        if (item != null)
        {
            _context.Carts.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> ChangeQuantity(int id, int change)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var item = await _context.Carts
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == id && c.CustomerId == user.Id);

        bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
                      Request.Headers.Accept.ToString().Contains("application/json") ||
                      Request.Query.ContainsKey("ajax");

        if (item != null)
        {
            item.Quantity += change;
            bool isRemoved = false;
            double unitPrice = item.Product?.Price ?? 0;

            if (item.Quantity <= 0)
            {
                _context.Carts.Remove(item);
                isRemoved = true;
            }

            await _context.SaveChangesAsync();

            if (isAjax)
            {
                return Json(new
                {
                    success = true,
                    isRemoved = isRemoved,
                    cartId = id,
                    newQuantity = item.Quantity,
                    unitPrice = unitPrice
                });
            }
        }
        else if (isAjax)
        {
            return Json(new { success = false, message = "Ürün bulunamadı" });
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> ClearCart()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var userCartItems = await _context.Carts
            .Where(c => c.CustomerId == user.Id)
            .ToListAsync();

        if (userCartItems.Any())
        {
            _context.Carts.RemoveRange(userCartItems);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}
