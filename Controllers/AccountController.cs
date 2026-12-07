using BlogMVC.Models;
using BlogMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BlogMVC.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly SignInManager<ApplicationUser> _signInManager;

    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly ILogger<AccountController> _logger;

    private readonly IAccountEmailService _accountEmailService;

    private readonly IAccountTokenService _accountTokenService;

    // Constructor
    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<AccountController> logger,
        IAccountEmailService accountEmailService,
        IAccountTokenService accountTokenService)
    {
        _userManager = userManager;

        _signInManager = signInManager;

        _roleManager = roleManager;

        _logger = logger;

        _accountEmailService = accountEmailService;

        _accountTokenService = accountTokenService;
    }

    // GET: /Account/Register
    // Üyelik formunu aç
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    // POST: /Account/Register
    // Yeni üye oluştur
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("RegistrationPolicy")]
    public async Task<IActionResult> Register(
        RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();

        var userName = model.UserName.Trim();

        var displayName = model.DisplayName.Trim();

        // Kullanıcı adının daha önce alınıp alınmadığını kontrol et
        var existingUser = await _userManager.FindByNameAsync(userName);

        if (existingUser != null)
        {
            ModelState.AddModelError(
                nameof(model.UserName),
                "Bu kullanıcı adı zaten kullanılıyor. Lütfen başka bir kullanıcı adı seçin."
            );

            return View(model);
        }

        const string memberRole = "Member";

        // MEMBER ROLÜNÜ KONTROL ET
        if (!await _roleManager.RoleExistsAsync(memberRole))
        {
            var roleResult = await _roleManager.CreateAsync(
                new IdentityRole(memberRole)
            );

            if (!roleResult.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Üyelik rolü oluşturulamadı."
                );

                return View(model);
            }
        }

        // YENİ KULLANICI OLUŞTUR
        var user = new ApplicationUser
        {
            DisplayName = displayName,
            UserName = userName,
            Email = email,
            EmailConfirmed = false
        };

        var createResult = await _userManager.CreateAsync(
            user,
            model.Password
        );

        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                if (error.Code == "DuplicateUserName")
                {
                    ModelState.AddModelError(
                        nameof(model.UserName),
                        "Bu kullanıcı adı zaten kullanılıyor."
                    );
                }
                else if (error.Code == "DuplicateEmail")
                {
                    ModelState.AddModelError(
                        nameof(model.Email),
                        "Bu e-posta adresi zaten kayıtlı."
                    );
                }
                else
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }
            }

            return View(model);
        }

        // MEMBER ROLÜNÜ ATA
        var roleAssignmentResult =
            await _userManager.AddToRoleAsync(
                user,
                memberRole
            );
        
        if (!roleAssignmentResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            ModelState.AddModelError(
                string.Empty,
                "Üyelşk rolü atanamadı. Lütfen tekrar deneyin."
            );

            return View(model);
        }

        try
        {
            var encodedToken =
                await _accountTokenService.GenerateEmailConfirmationCodeAsync(user);

            // DOĞRULAMA BAĞLANTISI OLUŞTUR
            var confirmationUrl = Url.Action(
                nameof(ConfirmEmail),
                "Account",
                new
                {
                    userId = user.Id,
                    code = encodedToken
                },
                Request.Scheme
            );

            if (string.IsNullOrWhiteSpace(confirmationUrl))
            {
                throw new InvalidOperationException(
                    "Doğrulama bağlantısı oluşturulamadı."
                );
            }

            // E-POSTA İÇERİĞİ
            await _accountEmailService.SendRegistrationConfirmationAsync(
                email,
                confirmationUrl
            );

            TempData["RegistrationMessage"] =
                "Üyeliğiniz oluşturuldu. Giriş yapmadan önce e-posta adresinizi doğrulayın.";
            
            return RedirectToAction(nameof(Login));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Kullanıcı doğrulama e-postası gönderilemedi."
            );

            // E-posta gönderilemediyse doğrulanmamış hesabı kaldır
            await _userManager.DeleteAsync(user);

            ModelState.AddModelError(
                string.Empty,
                "Doğrulama e-postası gönderilemedi. Lütfen daha sonra tekrar deneyin."
            );

            return View(model);
        }
    }

    // GET: /Account/ResendConfirmation
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResendConfirmation()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new ResendConfirmationViewModel());
    }

    // POST: /Account/ResendConfirmation
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("ResendConfirmationPolicy")]
    public async Task<IActionResult> ResendConfirmation(
        ResendConfirmationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();

        const string genericMessage =
            "Bu e-posta adresi kayıtlı ve henüz doğrulanmamışsa doğrulama bağlantısı gönderilecektir.";
        
        // Kullanıcıyı e-posta adresine göre bul
        var user = await _userManager.FindByEmailAsync(email);

        // Hesap bulunamazsa veya zaten doğrulanmışsa
        // aynı mesajı göstererek hesap bilgisini gizle
        if (user == null || user.EmailConfirmed)
        {
            TempData["ResendConfirmationMessage"] = genericMessage;

            return RedirectToAction(nameof(Login));
        }

        try
        {
            var encodedToken =
                await _accountTokenService.GenerateEmailConfirmationCodeAsync(user);

            // Yeni doğrulama bağlantısı oluştur
            var confirmationUrl = Url.Action(
                nameof(ConfirmEmail),
                "Account",
                new
                {
                    userId = user.Id,
                    code = encodedToken
                },
                Request.Scheme
            );

            if (string.IsNullOrWhiteSpace(confirmationUrl))
            {
                throw new InvalidOperationException(
                    "Doğrulama bağlantısı oluşturulamadı."
                );
            }

            await _accountEmailService.SendResendConfirmationAsync(
                email,
                confirmationUrl
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Doğrulama e-postası yeniden gönderilemedi."
            );
        }

        TempData["ResendConfirmationMessage"] = genericMessage;

        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/ForgotPassword
    // Şifremi unuttum sayfasını aç
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new ForgotPasswordViewModel());
    }

    // POST: /Account/ForgotPassword
    // Şifre sıfırlama bağlantısını e-posta ile gönder
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("ForgotPasswordPolicy")]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();

        const string genericMessage =
            "Eğer bu e-posta adresiyle kayıtlı ve doğrulanmış bir hesap varsa, şifre sıfırlama bağlantısı gönderilecektir.";
        
        // Kullanıcıyı e-posta adresine göre bul
        var user = await _userManager.FindByEmailAsync(email);

        // Kullanıcı yoksa veya e-posta doğrulanmamışsa
        // hesap bilgilerini açığa çıkarma
        if (user == null || !await _userManager.IsEmailConfirmedAsync(user))
        {
            TempData["ForgotPasswordMessage"] = genericMessage;

            return RedirectToAction(nameof(Login));
        }

        try
        {
            var encodedToken =
                await _accountTokenService.GeneratePasswordResetCodeAsync(user);

            // Şifre sıfırlama bağlantısını oluştur
            var resetUrl = Url.Action(
                nameof(ResetPassword),
                "Account",
                new
                {
                    email = user.Email,
                    code = encodedToken
                },
                Request.Scheme
            );

            if (string.IsNullOrWhiteSpace(resetUrl))
            {
                throw new InvalidOperationException(
                    "Şifre sıfırlama bağlantısı oluşturulamadı."
                );
            }

            await _accountEmailService.SendPasswordResetAsync(
                email,
                resetUrl
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Şifre sıfırlama e-postası gönderilemedi."
            );
        }

        TempData["ForgotPasswordMessage"] = genericMessage;

        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/ResetPassword
    // Yeni parola belirleme sayfasını aç
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(
        string? email,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(code))
        {
            TempData["ResetPasswordError"] =
                "Şifre sıfırlama bağlantısı geçersiz veya eksik.";
            
            return RedirectToAction(nameof(Login));
        }

        var model = new ResetPasswordViewModel
        {
            Email = email,
            Code = code
        };

        return View(model);
    }

    // POST: /Account/ResetPassword
    // Kullanıcının yeni parolasını kaydet
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("ResetPasswordPolicy")]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(
            model.Email.Trim()
        );

        if (user == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş."
            );

            return View(model);
        }

        string decodedToken;

        try
        {
            decodedToken = _accountTokenService.DecodeToken(
                model.Code
            );
        }
        catch (FormatException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Şifre sıfırlama bağlantısı geçersiz."
            );

            return View(model);
        }

        // Identity üzerinden yeni parolayı kaydet
        var result = await _userManager.ResetPasswordAsync(
            user,
            decodedToken,
            model.Password
        );

        if (result.Succeeded)
        {
            TempData["ResetPasswordMessage"] =
                "Parolanız başarıyla güncellendi. Yeni parolanızla giriş yapabilirsiniz.";
            
            return RedirectToAction(nameof(Login));
        }

        // Identity tarafından döndürülen hataları göster
        foreach (var error in result.Errors)
        {
            if (error.Code == "InvalidToken")
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş."
                );
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description
                );
            }
        }

        return View(model);
    }

    // GET: /Account/ConfirmEmail
    // E-posta adresini doğrula
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(
        string? userId,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(code))
        {
            TempData["EmailConfirmationError"] =
                "Doğrulama bağlantısı geçersiz.";
            
            return RedirectToAction(nameof(Login));
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            TempData["EmailConfirmationError"] =
                "Kullanıcı bulunamadı.";
            
            return RedirectToAction(nameof(Login));
        }

        if (user.EmailConfirmed)
        {
            TempData["EmailConfirmationMessage"] =
                "E-posta adresiniz zaten doğrulnmış.";
            
            return RedirectToAction(nameof(Login));
        }

        string decodedToken;

        try
        {
            decodedToken = _accountTokenService.DecodeToken(
                code
            );
        }
        catch (FormatException)
        {
            TempData["EmailConfirmationError"] =
                "Doğrulama bağlantısı geçersiz veya bozulmuş.";
            
            return RedirectToAction(nameof(Login));
        }

        // IDENTITY İLE E-POSTAYI DOĞRULA
        var result = await _userManager.ConfirmEmailAsync(
            user,
            decodedToken
        );

        if (result.Succeeded)
        {
            TempData["EmailConfirmationMessage"] =
                "E-posta adresiniz başarıyla doğrulandı. Artık giriş yapabilirsiniz.";
        }
        else
        {
            TempData["EmailConfirmationError"] =
                "E-posta doğrulaması başarısız. Bağlantının süresi dolmuş veya geçersiz olabilir.";
        }

        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/Login
    // Giriş sayfasını aç
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" }
                );
            }

            return RedirectToAction("Index", "Home");
        }

        var model = new LoginViewModel
        {
            ReturnUrl = returnUrl
        };

        return View(model);
    }

    // POST: /Account/Login
    // Kullanıcı giriş işlemi
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("LoginPolicy")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(
            model.Email.Trim()
        );

        if (user == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "E-posta adresi veya parola hatalı."
            );

            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true
        );

        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" }
                );
            }

            return RedirectToAction("Index", "Home");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(
                string.Empty,
                "Hesabınız çok fazla başarısız giriş nedeniyle geçici olarak kilitlendi."
            );
        }
        else if (result.IsNotAllowed)
        {
            ModelState.AddModelError(
                string.Empty,
                "Giriş yapmadan önce e-posta adresinizi doğrulamanız gerekiyor."
            );
        }
        else
        {
            ModelState.AddModelError(
                string.Empty,
                "E-posta adresi veya parola hatalı."
            );
        }

        return View(model);
    }

    // GET: /Account/ChangePassword
    // Parola değiştirme sayfasını aç
    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    // POST: /Account/ChangePassword
    // Kullanıcının parolasını değiştir
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("ChangePasswordPolicy")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Giriş yapmış kullanıcıyı bul
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound();
        }

        // Mevcut parolayı doğrula ve yeni parolayı kaydet
        var result = await _userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword
        );

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                if (error.Code == "PasswordMismatch")
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Mevcut parolanız hatalı."
                    );
                }
                else
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }
            }

            return View(model);
        }

        // Kullanıcının mevcut oturumunu yenile
        await _signInManager.RefreshSignInAsync(user);

        TempData["ChangePasswordMessage"] =
            "Parolanız başarıyla değiştirildi.";
        
        return RedirectToAction(nameof(ChangePassword));
    }

    // POST: /Account/Logout
    // Kullanıcı çıkış işlemi
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction(
            "Index",
            "Home"
        );
    }

    // GET: /Account/AccessDenied
    // Yetkisiz erişim sayfası
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}