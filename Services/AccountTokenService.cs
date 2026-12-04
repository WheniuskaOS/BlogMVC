using System.Text;
using BlogMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace BlogMVC.Services;

public class AccountTokenService : IAccountTokenService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountTokenService(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // E-posta doğrulama token'i oluştur
    public async Task<string> GenerateEmailConfirmationCodeAsync(
        ApplicationUser user)
    {
        var token =
            await _userManager.GenerateEmailConfirmationTokenAsync(user);
        
        return WebEncoders.Base64UrlEncode(
            Encoding.UTF8.GetBytes(token)
        );
    }

    // Şifre sıfırlama token'i oluştur
    public async Task<string> GeneratePasswordResetCodeAsync(
        ApplicationUser user)
    {
        var token =
            await _userManager.GeneratePasswordResetTokenAsync(user);
        
        return WebEncoders.Base64UrlEncode(
            Encoding.UTF8.GetBytes(token)
        );
    }

    // URL güvenli token'i çöz
    public string DecodeToken(string encodedToken)
    {
        return Encoding.UTF8.GetString(
            WebEncoders.Base64UrlDecode(encodedToken)
        );
    }
}