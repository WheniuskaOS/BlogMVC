using BlogMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlogMVC.Data;

public static class IdentitySeeder
{
    public static async Task SeedAdminAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        // Admin bilgilerini User Secrets üzerinden al
        var adminEmail =
            configuration["AdminAccount:Email"]?.Trim();
        
        var adminPassword =
            configuration["AdminAccount:Password"];
        
        var adminUserName =
            configuration["AdminAccount:UserName"]?.Trim();
        
        var adminDisplayName =
            configuration["AdminAccount:DisplayName"]?.Trim();
        
        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword) ||
            string.IsNullOrWhiteSpace(adminUserName) ||
            string.IsNullOrWhiteSpace(adminDisplayName))
        {
            throw new InvalidOperationException(
                "Admin hesap bilgileri eksik."
            );
        }

        // Identity servisleri
        var roleManager =
            serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        
        var userManager =
            serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        
        const string adminRoleName = "Admin";
        const string memberRoleName = "Member";

        // MEMBER ROLÜNÜ OLUŞTUR
        if (!await roleManager.RoleExistsAsync(memberRoleName))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole(memberRoleName)
            );

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Member rolü oluşturulamadı: " +
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description))
                );
            }
        }

        // ADMIN ROLÜNÜ OLUŞTUR
        if (!await roleManager.RoleExistsAsync(adminRoleName))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole(adminRoleName)
            );

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin rolü oluşturulamadı: " +
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description))
                );
            }
        }

        // ADMIN KULLANICISINI BUL
        var adminUser =
            await userManager.FindByEmailAsync(adminEmail);
        
        // Kullanıcı adı başka bir hesaba ait mi?
        var usernameOwner =
            await userManager.FindByNameAsync(adminUserName);
        
        if (usernameOwner != null &&
            (adminUser == null || usernameOwner.Id != adminUser.Id))
        {
            throw new InvalidOperationException(
                "Admin kullanıcı adı başka bir hesap tarafından kullanılıyor."
            );
        }

        // Kullanıcı yoksa oluştur
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminUserName,
                DisplayName = adminDisplayName,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var userResult = await userManager.CreateAsync(
                adminUser,
                adminPassword
            );

            if (!userResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin hesabı oluşturulamadı: " +
                    string.Join("; ",
                        userResult.Errors.Select(e => e.Description))
                );
            }
        }

        // Kullanıcı adını güncelle
        if (adminUser.UserName != adminUserName)
        {
            var usernameResult =
                await userManager.SetUserNameAsync(
                    adminUser,
                    adminUserName
                );
            
            if (!usernameResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin kullanıcı adı güncellenemedi: " +
                    string.Join("; ",
                        usernameResult.Errors.Select(e => e.Description))
                );
            }
        }

        // ADMIN GÖRÜNEN ADINI GÜNCELLE
        if (adminUser.DisplayName != adminUserName)
        {
            adminUser.DisplayName = adminDisplayName;

            var displayNameResult =
                await userManager.UpdateAsync(adminUser);
            
            if (!displayNameResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin görünen adı güncellenemedi: " +
                    string.Join("; ",
                        displayNameResult.Errors.Select(e => e.Description))
                );
            }
        }

        // ADMIN E-POSTA DOĞRULAMASI
        if (!adminUser.EmailConfirmed)
        {
            adminUser.EmailConfirmed = true;

            var updateResult =
                await userManager.UpdateAsync(adminUser);
            
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin e-posta doğrulaması güncellenemedi: " +
                    string.Join("; ",
                        updateResult.Errors.Select(e => e.Description))
                );
            }
        }

        // ADMIN ROLÜNE ATA
        if (!await userManager.IsInRoleAsync(
            adminUser, adminRoleName))
        {
            var assignmentResult =
                await userManager.AddToRoleAsync(
                    adminUser, adminRoleName
                );
            
            if (!assignmentResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin rolü kullanıcıya atanamadı: " +
                    string.Join("; ",
                        assignmentResult.Errors.Select(e => e.Description))
                );
            }
        }

        Console.WriteLine(
            "Admin hesabı, Admin rolü ve Member rolü hazır."
        );
    }
}