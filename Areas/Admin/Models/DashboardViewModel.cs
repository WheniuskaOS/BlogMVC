using BlogMVC.Models;

namespace BlogMVC.Areas.Admin.Models;

public class DashboardViewModel
{
    // Veritabanındaki toplam yazı sayısı
    public int TotalPosts { get; set; }

    // Son eklenen 5 blog yazısı
    public List<BlogPost> RecentPosts { get; set; } = new();

    // Veritabanındaki toplam yorum sayısı
    public int TotalComments { get; set; }

    // Son eklenen 5 yorum
    public List<BlogComment> RecentComments { get; set; } = new();

    // Son kayıt olan 5 üye
    public List<ApplicationUser> RecentMembers { get; set; } = new();

    // E-posta doğrulaması yapılmış toplam üye sayısı
    public int TotalMembers { get; set; }
}