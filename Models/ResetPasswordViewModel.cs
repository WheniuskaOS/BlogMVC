using System.ComponentModel.DataAnnotations;

namespace BlogMVC.Models
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(256)]
        [Display(Name = "E-posta Adresi")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni parola zorunludur.")]
        [MinLength(12, ErrorMessage = "Parola en az 12 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Parola")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Parolalar eşleşmiyor.")]
        [Display(Name = "Yeni Parola Tekrarı")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;
    }
}