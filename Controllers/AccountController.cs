using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using dotnet_trendyol.Models;
using dotnet_trendyol.Models.User;
using dotnet_trendyol.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_trendyol.Controllers;

public class AccountController : BaseController
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IEmailSender _emailSender;

    public AccountController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<Role> roleManager,
        DataContext context,
        IEmailSender emailSender) : base(context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _emailSender = emailSender;
    }

    [HttpGet]
    public IActionResult LogIn(string? returnUrl = "")
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> LogIn(LogIn model, string? returnUrl = null)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user != null)
            {
                await _signInManager.SignOutAsync();

                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

                if(result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Paralo Hatalı!");
                }
            
            }
            else
            {
                ModelState.AddModelError("", "Bu e-posta adresiyle kayıtlı bir kullanıcı bulunamadı.");
            }
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult SignUp(string? returnUrl)
    {
        TempData["url"] = returnUrl ?? string.Empty;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SignUp(SignUp model)
    {
        if (ModelState.IsValid)
        {
            var user = new User
            {
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                Gender = model.Gender,
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync("Customer"))
                {
                    await _roleManager.CreateAsync(new Role { Name = "Customer" });
                }
                
                await _userManager.AddToRoleAsync(user, "Customer");

                await _signInManager.SignInAsync(user, isPersistent: true);
                return RedirectToRoute(TempData["url"]);
            }

            foreach(var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }   
        }
        return View(model);
    }

    
    public async Task<IActionResult> LogOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Settings()
    {
        // var user = await _userManager.GetUserAsync(User);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);
        if (user == null)
        {
            return RedirectToAction("LogIn", "Account");
        }

        var model = new Settings
        {
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Gender = user.Gender
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Settings(Settings model)
    {
        if (ModelState.IsValid)
        {
            // var user = await _userManager.GetUserAsync(User);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null)
            {
                return RedirectToAction("LogIn", "Account");
            }

            user.UserName = model.UserName.Trim();
            user.Email = model.Email.Trim();
            user.Gender = model.Gender;

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                if (string.IsNullOrWhiteSpace(model.CurrentPassword))
                {
                    ModelState.AddModelError("CurrentPassword", "Şifrenizi değiştirmek için mevcut şifrenizi girmelisiniz.");
                    return View(model);
                }

                var passwordResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["Mesaj"] = "Hesap bilgileriniz başarıyla güncellendi.";
            return RedirectToAction("Settings");
        }
        return View(model);  
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ForgetPassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgetPassword(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Hata"] = "Lütfen e-posta adresinizi giriniz.";
            return View();
        }

        var user = await _userManager.FindByEmailAsync(email.Trim());

        if (user == null)
        {
            TempData["Hata"] = "Bu e-posta adresiyle kayıtlı bir kullanıcı bulunamadı.";
            return View();
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        // E-posta içinde çalışabilmesi için tam URL (https://domain/...) oluşturulur
        var resetLink = Url.Action("ResetPassword", "Account", new { userId = user.Id, token }, Request.Scheme);

        // Trendyol kurumsal temalı HTML e-posta şablonu
        var emailBody = $@"
        <div style=""font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; max-width: 600px; margin: 0 auto; background-color: #ffffff; border: 1px solid #e6e6e6; border-radius: 8px; overflow: hidden;"">
            <div style=""background-color: #f27a1a; padding: 24px; text-align: center;"">
                <h1 style=""color: #ffffff; margin: 0; font-size: 26px; font-weight: 700; letter-spacing: 1px;"">trendyol</h1>
            </div>
            <div style=""padding: 32px 28px;"">
                <h2 style=""color: #333333; margin-top: 0; font-size: 20px;"">Şifre Sıfırlama Talebi</h2>
                <p style=""color: #555555; font-size: 15px; line-height: 1.6;"">
                    Merhaba <strong>{user.UserName}</strong>,
                </p>
                <p style=""color: #555555; font-size: 15px; line-height: 1.6;"">
                    Hesabınız için bir şifre sıfırlama talebinde bulundunuz. Yeni bir şifre belirlemek için aşağıdaki butona tıklayabilirsiniz:
                </p>
                <div style=""text-align: center; margin: 32px 0;"">
                    <a href=""{resetLink}"" style=""background-color: #f27a1a; color: #ffffff; text-decoration: none; padding: 14px 32px; border-radius: 6px; font-size: 15px; font-weight: 600; display: inline-block; box-shadow: 0 4px 10px rgba(242, 122, 26, 0.3);"">
                        ŞİFREMİ SIFIRLA
                    </a>
                </div>
                <p style=""color: #888888; font-size: 13px; line-height: 1.5;"">
                    Eğer buton çalışmıyorsa aşağıdaki bağlantıyı tarayıcınızın adres çubuğuna kopyalayabilirsiniz:
                    <br />
                    <a href=""{resetLink}"" style=""color: #f27a1a; word-break: break-all;"">{resetLink}</a>
                </p>
                <hr style=""border: none; border-top: 1px solid #eeeeee; margin: 28px 0;"" />
                <p style=""color: #999999; font-size: 12px; margin-bottom: 0;"">
                    * Bu talebi siz gerçekleştirmediyseniz bu e-postayı güvenle dikkate almayabilirsiniz. Şifreniz değişmeyecektir.
                </p>
            </div>
            <div style=""background-color: #fafafa; padding: 16px; text-align: center; font-size: 12px; color: #999999; border-top: 1px solid #f0f0f0;"">
                Trendyol &bull; Tüm Hakları Saklıdır
            </div>
        </div>";

        try
        {
            await _emailSender.SendEmailAsync(user.Email!, "Trendyol - Şifre Sıfırlama Talebi", emailBody);
            TempData["Mesaj"] = "Şifre sıfırlama bağlantısı e-posta adresinize gönderildi. Lütfen gelen kutunuzu kontrol ediniz.";
        }
        catch (Exception)
        {
            TempData["Hata"] = "E-posta gönderilirken bir hata oluştu. Lütfen SMTP ayarlarını kontrol ediniz.";
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string userId, string token)
    {
        if (userId == null || token == null)
        {
            TempData["Hata"] = "Geçersiz şifre sıfırlama bağlantısı.";
            return RedirectToAction("LogIn");
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            TempData["Hata"] = "Kullanıcı bulunamadı.";
            return RedirectToAction("LogIn");
        }

        var model = new ResetPassword
        {
            Token = token,
            Email = user?.Email!
        };

        return View("ResetPassword", model);
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPassword model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("LogIn");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword!);

            if (result.Succeeded)
            {
                TempData["Mesaj"] = "Şifreniz başarıyla güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction("LogIn");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            } 
        }
        return View("ResetPassword", model);
    }
}

