using BlogMVC.Data;
using BlogMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace BlogMVC.Controllers;

public class PostsController : Controller
{
    private readonly BlogDbContext _context;

    private readonly UserManager<ApplicationUser> _userManager;

    public PostsController(
        BlogDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;

        _userManager = userManager;
    }

    // GET: /Posts
    // Bütün blog yazılarını listele
    public async Task<IActionResult> Index(string? searchTerm)
    {
        var query = _context.BlogPosts
            .AsNoTracking();
        
        // Arama terimi girilmişse filtrele
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();

            query = query.Where(p =>
                p.Title.Contains(searchTerm) ||
                p.Summary.Contains(searchTerm) ||
                p.Content.Contains(searchTerm)
            );
        }

        // Yazıları tarihe göre sırala
        var posts = await query
            .OrderByDescending(p => p.PublishedAt)
            .ToListAsync();
        
        // Arama terimini View tarafına aktar
        ViewData["SearchTerm"] = searchTerm;

        return View(posts);
    }

    // GET: /Posts/Details/1
    // Seçilen blog yazısının detaylarını göster
    public async Task<IActionResult> Details(int id)
    {
        var post = await _context.BlogPosts
            .AsNoTracking()
            .Include(p => p.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (post == null)
        {
            return NotFound();
        }

        return View(post);
    }

    // POST: /Posts/CreateComment
    // Blog yazısına yorum ekle
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("CommentPolicy")]
    public async Task<IActionResult> CreateComment(
        CreateCommentViewModel model)
    {
        // Blog yazısının varlığını kontrol et
        if (model.BlogPostId <= 0)
        {
            return BadRequest();
        }

        var postExists = await _context.BlogPosts
            .AnyAsync(p => p.Id == model.BlogPostId);
        
        if (!postExists)
        {
            return NotFound();
        }

        // Form doğrulaması
        if (!ModelState.IsValid)
        {
            TempData["CommentError"] =
                "Yorumunuz 2 ile 2000 karakter arasında olmalıdır.";
            
            return RedirectToAction(
                nameof(Details),
                new { id = model.BlogPostId }
            );
        }

        // Oturum açmış kullanıcıyı bul
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();   
        }

        // Yeni yorum oluştur
        var comment = new BlogComment
        {
            BlogPostId = model.BlogPostId,
            UserId = user.Id,
            Content = model.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        // Yorumu veritabanına kaydet
        _context.BlogComments.Add(comment);

        await _context.SaveChangesAsync();

        TempData["CommentSuccess"] =
            "Yorumunuz başarıyla gönderildi.";
        
        return RedirectToAction(
            nameof(Details),
            new { id = model.BlogPostId }
        );
    }
}