using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_trendyol.Areas.Admin.Controllers;

[Area("Admin")] 
[Authorize(Roles = "Admin")]
// [AllowAnonymous]
public class BaseController : Controller
{
    protected readonly DataContext _context;

    protected BaseController(DataContext context)
    { 
        _context = context;
    }
}
