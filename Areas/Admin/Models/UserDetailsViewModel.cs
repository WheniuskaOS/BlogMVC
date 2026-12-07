namespace BlogMVC.Areas.Admin.Models;

public class UserDetailsViewModel
{
    // Kullanıcı kimliği
    public string Id { get; set; } = string.Empty;

    // Temel kullanıcı bilgileri
    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    // E-posta ve telefon doğrulaması
    public bool EmailConfirmed { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    // Hesap güvenliği
    public bool TwoFactorEnabled { get; set; }

    public bool LockoutEnabled { get; set; }

    public bool IsLockedOut { get; set; }

    public int AccessFailedCount { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }

    // Kullanıcı kayıt tarihi
    public DateTime? CreatedAt { get; set; }

    // Kullanıcının rolleri
    public List<string> Roles { get; set; } = new();
}