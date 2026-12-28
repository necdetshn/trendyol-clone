using dotnet_trendyol.Areas.Admin.Models;
using dotnet_trendyol.Models;
using dotnet_trendyol.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_trendyol.Areas.Admin.Controllers;

public class RoleController : BaseController
{
    private readonly RoleManager<Role> _roleManager;

    public RoleController(RoleManager<Role> roleManager, DataContext context) : base(context)
    {
        _roleManager = roleManager;
    }

    public IActionResult Index()
    {
        var roles = _roleManager.Roles.ToList();
        return View(roles);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoleCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var role = new Role
            {
                Name = model.RoleName.Trim(),
            };

            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                TempData["Mesaj"] = $"{role.Name} rolü başarıyla oluşturuldu.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());

        if (role == null)
        {
            return NotFound();
        }

        var model = new RoleEditModel
        {
            Id = role.Id,
            RoleName = role.Name!,
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(RoleEditModel model)
    {
        if (ModelState.IsValid)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null)
            {
                return NotFound();
            }

            role.Name = model.RoleName.Trim();

            var result = await _roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                TempData["Mesaj"] = $"{role.Name} rolü başarıyla güncellendi.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }

        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());

        if (role == null)
        {
            return NotFound();
        }

        var result = await _roleManager.DeleteAsync(role);
        if (result.Succeeded)
        {
            TempData["Mesaj"] = $"{role.Name} rolü başarıyla silindi.";
        }
        else
        {
            TempData["Hata"] = "Rol silinirken bir hata meydana geldi.";
        }
        return RedirectToAction("Index");
    }
}