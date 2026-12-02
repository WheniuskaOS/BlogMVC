using System.Text;
using System.Text.Encodings.Web;
using BlogMVC.Models;
using BlogMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.RateLimiting;

namespace BlogMVC.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    private readonly SignInManager<IdentityUser> _signInManager;

    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IAppEmailSender _emailSender;

    private readonly ILogger<AccountController> _logger;

    // Constructor
    public AccountController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        IAppEmailSender emailSender,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;

        _signInManager = signInManager;

        _roleManager = roleManager;

        _emailSender = emailSender;

        _logger = logger;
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
        var user = new IdentityUser
        {
            UserName = email,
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
                ModelState.AddModelError(
                    string.Empty,
                    error.Description
                );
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
            // E-POSTA DOĞRULAMA TOKEN'I OLUŞTUR
            var token =
                await _userManager.GenerateEmailConfirmationTokenAsync(user);
            
            // Token'i URL güvenli formata dönüştür
            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token)
            );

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

            // HTML bağlantısını güvenli şekilde kodla
            var safeUrl = HtmlEncoder.Default.Encode(
                confirmationUrl
            );

            // E-POSTA İÇERİĞİ
            var emailMessage = $"""
                <div style="font-family: Arial, sans-serif;">
                    <h2>BlogMVC'ye Hoş Geldiniz!</h2>

                    <p>Üyelik işleminizi tamamlamak için
                    e-posta adresinizi doğrulamanız gerekiyor.</p>

                    <p>
                        <a href="{safeUrl}"
                            style="background-color:#0d6efd;
                                   color:white;
                                   padding:12px 20px;
                                   text-decoration:none;
                                   border-radius:6px;">
                            E-posta Adresimi Doğrula
                        </a>
                    </p>

                    <p>Bu işlemi siz başlatmadıysanız
                    bu e-postayı dikkate almayabilirsiniz.</p>

                    <p>BlogMVC Ekibi</p>
                </div>
                """;
            
            // GMAIL SMTP ÜZERİNDEN GÖNDER
            await _emailSender.SendEmailAsync(
                email,
                "BlogMVC - E-posta Doğrulama",
                emailMessage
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
            // Yeni doğrulama token'i oluştur
            var token =
                await _userManager.GenerateEmailConfirmationTokenAsync(user);
            
            // Token'i URL güvenli formata dönüştür
            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token)
            );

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

            var safeUrl = HtmlEncoder.Default.Encode(
                confirmationUrl
            );

            // E-posta içeriği
            var emailMessage = $"""
                <div style="font-family: Arial, sans-serif;">
                    <h2>BlogMVC E-posta Doğrulama</h2>

                    <p>Yeni doğrulama bağlantınızı kullanabilirsiniz.</p>

                    <p>
                        <a href="{safeUrl}"
                           style="background-color:#0d6efd;
                                  color:white;
                                  padding:12px 20px;
                                  text-decoration:none;
                                  border-radius:6px;">
                            E-posta Adresimi Doğrula
                        </a>
                    </p>

                    <p>BlogMVC Ekibi</p>
                </div>
                """;
            
            // Gmail SMTP üzerinden gönder
            await _emailSender.SendEmailAsync(
                email,
                "BlogMVC - Yeni E-posta Doğrulama Bağlantısı",
                emailMessage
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
            // Identity üzerinden şifre sıfırlama token'i oluştur
            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);
            
            // Token'i URL güvenli formata dönüştür
            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token)
            );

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

            var safeUrl = HtmlEncoder.Default.Encode(resetUrl);

            // E-posta içeriği
            var emailMessage = $"""
                <div style="font-family: Arial, sans-serif;">
                    <h2>BlogMVC - Şifre Sıfırlama</h2>

                    <p>Şifrenizi sıfırlamak için aşağıdaki bağlantıyı kullanabilirsiniz.</p>

                    <p>
                        <a href="{safeUrl}"
                           style="background-color:#0d6efd;
                                  color:white;
                                  padding:12px 20px;
                                  text-decoration:none;
                                  border-radius:6px;">
                           Şifremi sıfırla
                        </a>
                    </p>

                    <p>Bu isteği siz yapmadıysanız bu e-postayı dikkate almayabilirsiniz.</p>

                    <p>BlogMVC Ekibi</p>
                </div>
                """;
            
            // Gmail SMTP üzerinden gönder
            await _emailSender.SendEmailAsync(
                email,
                "BlogMVC - Şifre Sıfırlama",
                emailMessage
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
            decodedToken = Encoding.UTF8.GetString(
                WebEncoders.Base64UrlDecode(model.Code)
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
            decodedToken = Encoding.UTF8.GetString(
                WebEncoders.Base64UrlDecode(code)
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