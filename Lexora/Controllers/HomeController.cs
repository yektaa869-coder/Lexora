
using Lexora.Data;
using Lexora.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var articles = await _context.Articles
            .AsNoTracking()
            .Where(a => a.IsPublished)
            .Include(a => a.Category)
            .OrderByDescending(a => a.PublishedAt)
            .Take(8)
            .Select(a => new ArticleCardViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                Excerpt = a.Excerpt,
                FeaturedImageUrl = a.FeaturedImageUrl,
                CategoryName = a.Category.Name,
                PublishedAt = a.PublishedAt
            })
            .ToListAsync();

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        var model = new HomeViewModel
        {
            LatestArticles = articles,
            Categories = categories
        };

        return View(model);
    }
}
