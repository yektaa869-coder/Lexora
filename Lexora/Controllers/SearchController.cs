
using Lexora.Data;
using Lexora.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Controllers;

public class SearchController : Controller
{
    private readonly ApplicationDbContext _context;

    public SearchController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        const int pageSize = 12;

        page = Math.Max(1, page);

        var searchTerm = q?.Trim() ?? string.Empty;

        if (searchTerm.Length > 100)
            searchTerm = searchTerm[..100];

        var model = new SearchPageViewModel
        {
            Query = searchTerm,
            CurrentPage = page,
            PageSize = pageSize
        };

        ViewData["Title"] = string.IsNullOrWhiteSpace(searchTerm)
            ? "Search"
            : $"Search: {searchTerm}";

        if (string.IsNullOrWhiteSpace(searchTerm))
            return View("Results", model);

        var articlesQuery = _context.Articles
            .AsNoTracking()
            .Where(a => a.IsPublished)
            .Where(a =>
                a.Title.Contains(searchTerm) ||
                (a.Excerpt != null && a.Excerpt.Contains(searchTerm)) ||
                a.Content.Contains(searchTerm) ||
                a.Category.Name.Contains(searchTerm));

        model.TotalResults = await articlesQuery.CountAsync();

        var totalPages = model.TotalPages;

        if (totalPages > 0)
            page = Math.Min(page, totalPages);
        else
            page = 1;

        model.CurrentPage = page;

        model.Results = await articlesQuery
            .OrderByDescending(a => a.PublishedAt ?? a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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

        return View("Results", model);
    }
}
