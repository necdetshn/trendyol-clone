using dotnet_trendyol.Areas.Admin.Models;
using dotnet_trendyol.Models;
using dotnet_trendyol.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_trendyol.Areas.Admin.Controllers;

public class UserController : BaseController
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    public UserController(UserManager<User> userManager, RoleManager<Role> roleManager, DataContext context) : base(context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index(string? url)
    {
        IList<User> users;

        // 1. Role göre filtreleme: url parametresi doluysa o role ait kullanıcıları getir
        if (!string.IsNullOrEmpty(url))
        {
            users = await _userManager.GetUsersInRoleAsync(url);
        }
        else
        {
            users = await _userManager.Users.ToListAsync();
        }

        // 2. Kullanıcıların rollerini sözlüğe çek
        var userRoles = new Dictionary<int, IList<string>>();
        foreach (var user in users)
        {
            userRoles[user.Id] = await _userManager.GetRolesAsync(user);
        }

        // 3. Role göre sıralama: Admin olanlar önce, ardından diğer rollere sahip olanlar, en son rolü olmayanlar
        users = users
            .OrderBy(u => userRoles.ContainsKey(u.Id) && userRoles[u.Id].Contains("Admin") ? 0
                        : userRoles.ContainsKey(u.Id) && userRoles[u.Id].Any() ? 1
                        : 2)
            .ThenBy(u => u.UserName)
            .ToList();

        // 4. View için gerekli ViewBag değerleri
        ViewBag.Roles = await _roleManager.Roles.ToListAsync();
        ViewBag.SelectedUrl = url;
        ViewBag.UserRoles = userRoles;

        return View(users);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Roles = _roleManager.Roles.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new User
            {
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                Gender = model.Gender
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                if (model.Roles != null && model.Roles.Any())
                {
                    await _userManager.AddToRolesAsync(user, model.Roles);
                }
                
                TempData["Mesaj"] = $"{user.UserName} kullanıcısı başarıyla oluşturuldu.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }

        ViewBag.Roles = _roleManager.Roles.ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
        {
            return NotFound();
        }

        var userRoles = await _userManager.GetRolesAsync(user);

        var model = new UserEditModel
        {
            Id = user.Id.ToString(),
            UserName = user.UserName!,
            Email = user.Email!,
            Gender = user.Gender,
            Roles = userRoles.ToList()
        };

        ViewBag.Roles = _roleManager.Roles.ToList();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UserEditModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            user.UserName = model.UserName.Trim();
            user.Email = model.Email.Trim();
            user.Gender = model.Gender;
            
            // IA
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                await _userManager.RemovePasswordAsync(user);
                var passwordResult = await _userManager.AddPasswordAsync(user, model.Password);

                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    ViewBag.Roles = _roleManager.Roles.ToList();
                    return View(model);
                }
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // 1. Kullanıcının şu anki tüm rollerini al
                var currentRoles = await _userManager.GetRolesAsync(user);

                // 2. Eski rollerini temizle
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

                // 3. Yeni seçilen bir rol varsa onu ata
                if (model.Roles!=null && model.Roles.Any())
                {
                    await _userManager.AddToRolesAsync(user, model.Roles);
                }

                TempData["Mesaj"] = $"{user.UserName} kullanıcısı başarıyla güncellendi.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }

        ViewBag.Roles = _roleManager.Roles.ToList();
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
        {
            return NotFound();
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            TempData["Mesaj"] = $"{user.UserName} kullanıcısı başarıyla silindi.";
        }
        else
        {
            TempData["Hata"] = "Kullanıcı silinirken bir hata meydana geldi.";
        }
        return RedirectToAction("Index");
    }
}