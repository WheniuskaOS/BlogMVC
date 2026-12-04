using System.Threading.RateLimiting;
using BlogMVC.Data;
using BlogMVC.Models;
using BlogMVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC servislerini ekle
builder.Services.AddControllersWithViews();

// Üyelik kayıt isteklerini sınırlandır
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;
    
    options.AddPolicy("RegistrationPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );

    // Giriş isteklerini sınırlandır
    options.AddPolicy("LoginPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );

    // E-posta doğrulamasını yeniden gönderme isteklerini sınırlandır
    options.AddPolicy("ResendConfirmationPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );

    // Şifre sıfırlama e-postası isteklerini sınırlandır
    options.AddPolicy("ForgotPasswordPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );

    // Yeni parola belirleme isteklerini sınırlandır
    options.AddPolicy("ResetPasswordPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );

    // Parola değiştirme isteklerini sınırlandır
    options.AddPolicy("ChangePasswordPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );
    
    // Blog yorum gönderme isteklerini sınırlandır
    options.AddPolicy("CommentPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            }
        )
    );

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType =
            "text/plain; charset=utf-8";
        
        await context.HttpContext.Response.WriteAsync(
            "Çok fazla istek gönderdiniz. Lütfen bir süre sonra tekrar deneyin.",
            cancellationToken
        );
    };
});

// E-posta ayarlarını yapılandır
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
);

// E-posta gönderim servisini kaydet
builder.Services.AddTransient<
    IAppEmailSender,
    SmtpEmailSender
>();

// Hesap e-posta servisini kaydet
builder.Services.AddTransient<
    IAccountEmailService,
    AccountEmailService
>();

// Hesap token servisini kaydet
builder.Services.AddTransient<
    IAccountTokenService,
    AccountTokenService
>();

// SQL Server bağlantı bilgisini al
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Veritabanı bağlantı bilgisi bulunamadı."
    );

// DbContext'i sisteme tanıt
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlServer(connectionString)
);

// ASP.NET Core Identity yapılandırması
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Kullanıcı ayarları
    options.User.RequireUniqueEmail = true;

    // Parola güvenliği
    options.Password.RequiredLength = 12;

    // Hesap kilitleme ayarları
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);
    
    // E-posta doğrulaması zorunlu
    options.SignIn.RequireConfirmedEmail = true;

    // Hesap onayını ayrıca e-posta doğrulaması üzerinden yönetiyoruz
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<BlogDbContext>()
.AddDefaultTokenProviders();

// Giriş çerezi ayarları
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "BlogMVC.Identity";
    options.Cookie.HttpOnly = true;

    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Yetkilendirme servisleri
builder.Services.AddAuthorization();

var app = builder.Build();

// GELİŞTİRME ORTAMINDA ADMIN HESABI OLUŞTUR
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    await IdentitySeeder.SeedAdminAsync(
        scope.ServiceProvider,
        app.Configuration
    );
}

// Hata yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

// Kullanıcı kimliğini doğrula
app.UseAuthentication();

// Kullanıcının yetkilerini kontrol et
app.UseAuthorization();

// Statik dosyalar
app.MapStaticAssets();

// ADMIN ALANI YÖNLENDİRMESİ
app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}"
);

// NORMAL MVC YÖNLENDİRMESİ
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();