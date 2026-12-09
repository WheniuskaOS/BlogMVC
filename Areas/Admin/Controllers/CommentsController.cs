using BlogMVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CommentsController : Controller
{
    private readonly BlogDbContext _context;

    public CommentsController(BlogDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Comments
    // Bütün yorumları listele
    public async Task<IActionResult> Index()
    {
        var comments = await _context.BlogComments
            .AsNoTracking()
            .Include(c => c.BlogPost)
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        
        return View(comments);
    }

    // POST: /Admin/Comments/Delete/1
    // Seçilen yorumu sil

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await _context.BlogComments
            .FirstOrDefaultAsync(c => c.Id == id);
        
        if (comment == null)
        {
            return NotFound(new { success = false, message = "Silinecek yorum bulunamadı." });
        }

        _context.BlogComments.Remove(comment);
        await _context.SaveChangesAsync();
        
        // Sayfa yenilemek yerine JS'in okuyabileceği JSON verisi dönüyoruz
        return Ok(new { success = true, message = "Yorum başarıyla silindi." });
    }
}