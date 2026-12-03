using System.ComponentModel.DataAnnotations;

namespace BlogMVC.Models;

public class CreateCommentViewModel
{
    // Yorumun ait olduğu blog yazısı
    [Required]
    [Range(1, int.MaxValue)]
    public int BlogPostId { get; set; }

    // Yorum içeriği
    [Required(ErrorMessage = "Yorum alanı boş bırakılamaz.")]
    [StringLength(
        2000,
        MinimumLength = 2,
        ErrorMessage = "Yorum 2 ile 2000 karakter arasında olmalıdır."
    )]
    [Display(Name = "Yorumunuz")]
    public string Content { get; set; } = string.Empty;
}