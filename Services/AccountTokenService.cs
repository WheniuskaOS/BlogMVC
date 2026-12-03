using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace BlogMVC.Services;

public class AccountTokenService : IAccountTokenService
{
    private readonly UserManager<IdentityUser> _userManager;

    public AccountTokenService(
        UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    // E-posta doğrulama token'i oluştur
    public async Task<string> GenerateEmailConfirmationCodeAsync(
        IdentityUser user)
    {
        var token =
            await _userManager.GenerateEmailConfirmationTokenAsync(user);
        
        return WebEncoders.Base64UrlEncode(
            Encoding.UTF8.GetBytes(token)
        );
    }

    // Şifre sıfırlama token'i oluştur
    public async Task<string> GeneratePasswordResetCodeAsync(
        IdentityUser user)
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