namespace BlogMVC.Areas.Admin.Models;

public class UserManagementViewModel
{
    // Kullanıcı listesi
    public List<UserListItemViewModel> Users { get; set; } = new();
}

public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string? UserName { get; set; }

    public string? Email { get; set; }

    // E-posta doğrulama durumu
    public bool EmailConfirmed { get; set; }

    // Kayıt tarihi
    public DateTime? CreatedAt { get; set; }

    // Kullanıcının rolleri
    public List<string> Roles { get; set; } = new();
}