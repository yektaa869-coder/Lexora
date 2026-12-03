using Lexora.Data;
using Lexora.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Controllers;

public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewData["Title"] = "Categories";

        return View(categories);
    }

    public async Task<IActionResult> Details(
        string slug,
        int page = 1)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        page = Math.Max(1, page);

        const int pageSize = 12;

        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.Slug == slug && c.IsActive);

        if (category == null)
        {
            return NotFound();
        }

        var articlesQuery = _context.Articles
            .AsNoTracking()
            .Where(a =>
                a.CategoryId == category.Id &&
                a.IsPublished);

        var totalResults = await articlesQuery.CountAsync();

        var totalPages = (int)Math.Ceiling(
            totalResults / (double)pageSize);

        if (totalPages > 0)
        {
            page = Math.Min(page, totalPages);
        }
        else
        {
            page = 1;
        }

        var articles = await articlesQuery
            .OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ArticleCardViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                Excerpt = a.Excerpt,
                FeaturedImageUrl = a.FeaturedImageUrl,
                CategoryName = category.Name,
                PublishedAt = a.PublishedAt
            })
            .ToListAsync();

        var model = new CategoryDetailsViewModel
        {
            Category = category,
            Articles = articles,
            CurrentPage = page,
            PageSize = pageSize,
            TotalResults = totalResults
        };

        ViewData["Title"] = category.Name;
        ViewData["Description"] = category.Description;

        return View(model);
    }
}