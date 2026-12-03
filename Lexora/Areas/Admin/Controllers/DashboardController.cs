using Lexora.Data;
using Lexora.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            TotalArticles = await _context.Articles.CountAsync(),

            PublishedArticles = await _context.Articles
                .CountAsync(a => a.IsPublished),

            DraftArticles = await _context.Articles
                .CountAsync(a => !a.IsPublished),

            TotalCategories = await _context.Categories.CountAsync(),

            TotalUsers = await _context.Users.CountAsync(),

            RecentArticles = await _context.Articles
                .AsNoTracking()
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .Select(a => new ArticleCardViewModel
                {
                    Id = a.Id,
                    Title = a.Title,
                    Slug = a.Slug,
                    CategoryName = a.Category.Name,
                    PublishedAt = a.PublishedAt
                })
                .ToListAsync()
        };

        return View(model);
    }
}