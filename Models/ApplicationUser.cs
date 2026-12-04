using Microsoft.AspNetCore.Identity;

namespace BlogMVC.Models;

public class ApplicationUser : IdentityUser
{
    // Kullanıcının kayıt tarihi (UTC)
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
}