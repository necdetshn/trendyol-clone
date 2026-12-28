using Microsoft.AspNetCore.Identity;

namespace dotnet_trendyol.Models.User;

public class User : IdentityUser<int>
{
    public string? Gender { get; set; }
}
