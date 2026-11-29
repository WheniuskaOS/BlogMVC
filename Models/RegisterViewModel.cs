using System.ComponentModel.DataAnnotations;

namespace BlogMVC.Models;

public class RegisterViewModel
{
    // E-posta adresi
    [Required(ErrorMessage = "E-posta adresi zorunlu.")]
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