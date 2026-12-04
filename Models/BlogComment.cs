using Microsoft.AspNetCore.Identity;

namespace BlogMVC.Models;

public class BlogComment
{
    // Yorumun benzersiz kimliği
    public int Id { get; set; }

    // Yorumun ait olduğu blog yazısı
    public int BlogPostId { get; set; }

    public BlogPost BlogPost { get; set; } = null!;

    // Yorumu yazan kullanıcının kimliği
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    // Yorum içeriği
    public string Content { get; set; } = string.Empty;

    // Yorumun oluşturulma tarihi
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}