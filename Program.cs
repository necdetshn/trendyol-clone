using dotnet_trendyol.Models;
using dotnet_trendyol.Models.User;
using dotnet_trendyol.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

builder.Services.AddDbContext<DataContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlite(connectionString);
});

builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<DataContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 0;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;

    options.User.RequireUniqueEmail=true;

    options.User.AllowedUserNameCharacters="abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ;0123456789-._@+";
    
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/LogIn";           // Giriş yapmamışsa yönlendirilecek sayfa
    options.LogoutPath = "/Account/LogOut";
    options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisi yetersizse (örn: Admin değilse) yönlendirilecek sayfa
    options.Cookie.Name = "SepetikaAuth";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);   // Çerezin (oturumun) ömrü
    options.SlidingExpiration = true;                // Kullanıcı sitede işlem yaptıkça süreyi uzatır
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "admin_category",
    pattern: "Admin/Product/{url}",
    defaults: new { area = "Admin", controller = "Product", action = "Index" },
    constraints: new { url = @"^(?!(?i)(Create|Edit|Delete|Index)$).*$" })
    .WithStaticAssets();

app.MapControllerRoute(
    name: "admin_user_role",
    pattern: "Admin/User/{url}",
    defaults: new { area = "Admin", controller = "User", action = "Index" },
    constraints: new { url = @"^(?!(?i)(Create|Edit|Delete|Index)$).*$" })
    .WithStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
