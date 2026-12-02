using System.ComponentModel.DataAnnotations;

namespace BlogMVC.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(256)]
        [Display(Name = "E-posta Adresi")]
        public string Email { get; set; } = string.Empty;
    }
}