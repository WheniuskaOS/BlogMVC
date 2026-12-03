using BlogMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogMVC.Controllers;

public class PostsController : Controller
{
    private readonly BlogDbContext _context;

    public PostsController(BlogDbContext context)
    {
        _context = context;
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
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (post == null)
        {
            return NotFound();
        }

        return View(post);
    }
}