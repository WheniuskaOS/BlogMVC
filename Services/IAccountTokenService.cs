using Microsoft.AspNetCore.Identity;

namespace BlogMVC.Services;

public interface IAccountTokenService
{
    Task<string> GenerateEmailConfirmationCodeAsync(
        IdentityUser user
    );

    Task<string> GeneratePasswordResetCodeAsync(
        IdentityUser user
    );

    string DecodeToken(string encodedToken);
}