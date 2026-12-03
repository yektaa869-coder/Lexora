
using Lexora.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Controllers;

public class ArticlesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ArticlesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var article = await _context.Articles
            .AsNoTracking()
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a =>
                a.Slug == slug && a.IsPublished);

        if (article == null)
        {
            return NotFound();
        }

        ViewData["Title"] = article.MetaTitle
            ?? article.Title;

        ViewData["Description"] = article.MetaDescription
            ?? article.Excerpt;

        return View(article);
    }
}
