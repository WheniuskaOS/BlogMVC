using BlogMVC.Areas.Admin.Models;
using BlogMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BlogMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly BlogDbContext _context;

    // Veritabanı bağlantısı
    public DashboardController(BlogDbContext context)
    {
        _context = context;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            // Toplam yazı sayısı
            TotalPosts = await _context.BlogPosts.CountAsync(),

            // Son 5 blog yazısı
            RecentPosts = await _context.BlogPosts
                .AsNoTracking()
                .OrderByDescending(p => p.PublishedAt)
                .ThenByDescending(p => p.Id)
                .Take(5)
                .ToListAsync(),
            
            // Toplam yorum sayısı
            TotalComments = await _context.BlogComments.CountAsync(),

            // Son 5 yorum
            RecentComments = await _context.BlogComments
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.BlogPost)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .Take(5)
                .ToListAsync(),
            
            // Son kayıt olan 5 doğrulanmış üye
            RecentMembers = await (
                from user in _context.Users.AsNoTracking()
                join userRole in _context.UserRoles
                    on user.Id equals userRole.RoleId
                join role in _context.Roles
                    on userRole.RoleId equals role.Id
                where role.Name == "Member"
                    && user.EmailConfirmed
                    && user.CreatedAt.HasValue
                orderby user.CreatedAt descending, user.Id descending
                select user
            )
            .Take(5)
            .ToListAsync(),
            
            // Toplam doğrulanmış Member sayısı
            TotalMembers = await (
                from user in _context.Users
                join userRole in _context.UserRoles
                    on user.Id equals userRole.UserId
                join role in _context.Roles
                    on userRole.RoleId equals role.Id
                where role.Name == "Member" && user.EmailConfirmed
                select user.Id
            ).Distinct().CountAsync(),
        };

        return View(model);
    }
}