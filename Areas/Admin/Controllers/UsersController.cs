using BlogMVC.Areas.Admin.Models;
using BlogMVC.Models;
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

    public UsersController(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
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
}