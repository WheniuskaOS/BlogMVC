using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BlogMVC.Models;

public class ApplicationUser : IdentityUser
{
    // Kullanıcının herkese görünen adı
    [MaxLength(60)]
    public string? DisplayName { get; set; }

    // Kullanıcının kayıt tarihi (UTC)
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
}