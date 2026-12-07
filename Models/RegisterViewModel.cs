using System.ComponentModel.DataAnnotations;

namespace BlogMVC.Models;

public class RegisterViewModel
{
    // Kullanıcının gerçek adı veya görünen adı
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(60, ErrorMessage = "Ad soyad en fazla 60 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string DisplayName { get; set; } = string.Empty;

    // Benzersiz kullanıcı adı
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(
        30,
        MinimumLength = 3,
        ErrorMessage = "Kullanıcı adı 3 ile 30 karakter arasında olmalıdır."
    )]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    // E-posta adresi
    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256)]
    [Display(Name = "E-posta Adresi")]
    public string Email { get; set; } = string.Empty;

    // Parola
    [Required(ErrorMessage = "Parola zorunludur.")]
    [MinLength(12, ErrorMessage = "Parola en az 12 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string Password { get; set; } = string.Empty;

    // Parola tekrar
    [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor.")]
    [Display(Name = "Parola Tekrar")]
    public string ConfirmPassword { get; set; } = string.Empty;
}