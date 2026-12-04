using BlogMVC.Models;
using Microsoft.AspNetCore.Identity;

namespace BlogMVC.Services;

public interface IAccountTokenService
{
    Task<string> GenerateEmailConfirmationCodeAsync(
        ApplicationUser user
    );

    Task<string> GeneratePasswordResetCodeAsync(
        ApplicationUser user
    );

    string DecodeToken(string encodedToken);
}