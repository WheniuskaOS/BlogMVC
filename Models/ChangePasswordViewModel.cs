using System.ComponentModel.DataAnnotations;

namespace BlogMVC.Models;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Mevcut parola zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut Parola")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni parola zorunludur.")]
    [MinLength(12, ErrorMessage = "Parola en az 12 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Parolalar eşleşmiyor.")]
    [Display(Name = "Yeni parola Tekrarı")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}