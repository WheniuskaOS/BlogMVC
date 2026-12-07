using BlogMVC.Areas.Admin.Models;
using BlogMVC.Models;
using BlogMVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly BlogDbContext _context;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        BlogDbContext context)
    {
        _userManager = userManager;

        _context = context;
    }

    // GET: /Admin/Users
    // Bütün kullanıcıları listele
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ThenBy(u => u.UserName)
            .ToListAsync();
        
        var userList = new List<UserListItemViewModel>();

        foreach (var user in users)
        {
            // Kullanıcının rollerini getir
            var roles = await _userManager.GetRolesAsync(user);

            userList.Add(new UserListItemViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                CreatedAt = user.CreatedAt,
                Roles = roles.ToList()
            });
        }

        var model = new UserManagementViewModel
        {
            Users = userList
        };

        return View(model);
    }

    // GET: /Admin/Users/Details/{id}
    // Kullanıcı detaylarını görüntüle
    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        // Kullanıcıyı kimliğine göre bul
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        // Kullanıcının rollerini getir
        var roles = await _userManager.GetRolesAsync(user);

        // Kullanıcı detaylarını hazırla
        var model = new UserDetailsViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,

            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,

            TwoFactorEnabled = user.TwoFactorEnabled,
            LockoutEnabled = user.LockoutEnabled,
            IsLockedOut = await _userManager.IsLockedOutAsync(user),
            AccessFailedCount = user.AccessFailedCount,
            LockoutEnd = user.LockoutEnd,

            CreatedAt = user.CreatedAt,
            Roles = roles.ToList()
        };

        return View(model);
    }

    // POST: /Admin/Users/Delete
    // Kullanıcı hesabını sil
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            TempData["ErrorMessage"] =
                "Kullanıcı bulunamadı.";
            
            return RedirectToAction(nameof(Index));
        }

        // Kendi Admin hesabımızı silemeyelim
        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] =
                "Kendi hesabınızı bu bölümden silemezsiniz.";
            
            return RedirectToAction(nameof(Index));
        }

        // Admin hesaplarının silinmesini engelle
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["ErrorMessage"] =
                "Admin hesapları bu bölümden silinemez.";
            
            return RedirectToAction(nameof(Index));
        }

        // Yorum yazmış kullanıcıların silinmesini engelle
        var hasComments = await _context.BlogComments
            .AnyAsync(c => c.UserId == user.Id);
        
        if (hasComments)
        {
            TempData["ErrorMessage"] =
                "Bu kullanıcının yorumları bulunduğu için hesap silinemiyor.";
            
            return RedirectToAction(nameof(Index));
        }

        // Identity üzerinden kullanıcıyı sil
        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] =
                "Kullanıcı hesabı silinemedi.";
            
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            $"{user.Email} hesabı başarıyla silindi.";
        
        return RedirectToAction(nameof(Index));
    }
}