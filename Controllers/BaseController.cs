using dotnet_trendyol.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_trendyol.Controllers;

public class BaseController : Controller
{
    protected readonly DataContext _context;
    protected BaseController(DataContext context)
    { 
        _context = context;
    }
}