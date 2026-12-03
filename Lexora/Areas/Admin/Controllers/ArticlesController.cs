using Lexora.Data;
using Lexora.Models;
using Lexora.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ArticlesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AllowedExtensions =
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private const long MaxImageSize = 5 * 1024 * 1024;

    public ArticlesController(
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        page = Math.Max(1, page);

        const int pageSize = 15;

        var query = _context.Articles.AsNoTracking();

        var totalArticles = await query.CountAsync();

        var totalPages = (int)Math.Ceiling(
            totalArticles / (double)pageSize);

        page = totalPages > 0
            ? Math.Min(page, totalPages)
            : 1;

        var articles = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ArticleItemViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                CategoryName = a.Category.Name,
                IsPublished = a.IsPublished,
                CreatedAt = a.CreatedAt,
                PublishedAt = a.PublishedAt
            })
            .ToListAsync();

        return View(new AdminArticleListViewModel
        {
            Articles = articles,
            TotalArticles = totalArticles,
            CurrentPage = page,
            PageSize = pageSize
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminArticleFormViewModel();

        await LoadCategoriesAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdminArticleFormViewModel model)
    {
        await LoadCategoriesAsync(model);

        model.Title = model.Title?.Trim() ?? string.Empty;
        model.Slug = model.Slug?.Trim() ?? string.Empty;

        if (await _context.Articles.AnyAsync(
            a => a.Slug == model.Slug))
        {
            ModelState.AddModelError(
                nameof(model.Slug),
                "This slug is already in use.");
        }

        var categoryExists = await _context.Categories.AnyAsync(
            c => c.Id == model.CategoryId && c.IsActive);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Please select an active category.");
        }

        if (model.FeaturedImage != null &&
            !await IsValidImageAsync(model.FeaturedImage))
        {
            ModelState.AddModelError(
                nameof(model.FeaturedImage),
                "Choose a valid JPG, PNG or WEBP image smaller than 5 MB.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? imageUrl = null;

        try
        {
            if (model.FeaturedImage != null)
            {
                imageUrl = await SaveImageAsync(model.FeaturedImage);
            }

            var article = new Article
            {
                Title = model.Title,
                Slug = model.Slug,
                Excerpt = model.Excerpt?.Trim(),
                Content = model.Content,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaDescription = model.MetaDescription?.Trim(),
                FeaturedImageUrl = imageUrl,
                CategoryId = model.CategoryId,
                IsPublished = model.IsPublished,
                CreatedAt = DateTime.UtcNow,
                PublishedAt = model.IsPublished
                    ? DateTime.UtcNow
                    : null
            };

            _context.Articles.Add(article);

            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(imageUrl);
            throw;
        }

        TempData["Success"] = "Article created successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var article = await _context.Articles.FindAsync(id);

        if (article == null)
        {
            return NotFound();
        }

        var model = new AdminArticleFormViewModel
        {
            Id = article.Id,
            Title = article.Title,
            Slug = article.Slug,
            Excerpt = article.Excerpt,
            Content = article.Content,
            MetaTitle = article.MetaTitle,
            MetaDescription = article.MetaDescription,
            ExistingImageUrl = article.FeaturedImageUrl,
            CategoryId = article.CategoryId,
            IsPublished = article.IsPublished
        };

        await LoadCategoriesAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        AdminArticleFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var article = await _context.Articles.FindAsync(id);

        if (article == null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync(model);

        model.Title = model.Title?.Trim() ?? string.Empty;
        model.Slug = model.Slug?.Trim() ?? string.Empty;

        if (await _context.Articles.AnyAsync(
            a => a.Slug == model.Slug && a.Id != id))
        {
            ModelState.AddModelError(
                nameof(model.Slug),
                "This slug is already in use.");
        }

        var categoryExists = await _context.Categories.AnyAsync(
            c => c.Id == model.CategoryId && c.IsActive);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Please select an active category.");
        }

        if (model.FeaturedImage != null &&
            !await IsValidImageAsync(model.FeaturedImage))
        {
            ModelState.AddModelError(
                nameof(model.FeaturedImage),
                "Choose a valid JPG, PNG or WEBP image smaller than 5 MB.");
        }

        if (!ModelState.IsValid)
        {
            model.ExistingImageUrl = article.FeaturedImageUrl;
            return View(model);
        }

        var oldImageUrl = article.FeaturedImageUrl;
        string? newImageUrl = null;

        try
        {
            if (model.FeaturedImage != null)
            {
                newImageUrl = await SaveImageAsync(model.FeaturedImage);
            }

            var wasPublished = article.IsPublished;

            article.Title = model.Title;
            article.Slug = model.Slug;
            article.Excerpt = model.Excerpt?.Trim();
            article.Content = model.Content;
            article.MetaTitle = model.MetaTitle?.Trim();
            article.MetaDescription = model.MetaDescription?.Trim();
            article.CategoryId = model.CategoryId;
            article.IsPublished = model.IsPublished;
            article.UpdatedAt = DateTime.UtcNow;

            if (!wasPublished && model.IsPublished)
            {
                article.PublishedAt = DateTime.UtcNow;
            }
            else if (!model.IsPublished)
            {
                article.PublishedAt = null;
            }

            if (newImageUrl != null)
            {
                article.FeaturedImageUrl = newImageUrl;
            }

            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(newImageUrl);
            throw;
        }

        if (newImageUrl != null)
        {
            DeleteImage(oldImageUrl);
        }

        TempData["Success"] = "Article updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var article = await _context.Articles.FindAsync(id);

        if (article == null)
        {
            return NotFound();
        }

        var imageUrl = article.FeaturedImageUrl;

        _context.Articles.Remove(article);

        await _context.SaveChangesAsync();

        DeleteImage(imageUrl);

        TempData["Success"] = "Article deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(
        AdminArticleFormViewModel model)
    {
        model.Categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            })
            .ToListAsync();
    }

    private static async Task<bool> IsValidImageAsync(
        IFormFile image)
    {
        if (image.Length <= 0 || image.Length > MaxImageSize)
        {
            return false;
        }

        var extension = Path.GetExtension(image.FileName)
            .ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            return false;
        }

        var header = new byte[12];

        await using var stream = image.OpenReadStream();

        var bytesRead = await stream.ReadAsync(header.AsMemory());

        bool isJpeg =
            extension is ".jpg" or ".jpeg" &&
            bytesRead >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;

        bool isPng =
            extension == ".png" &&
            bytesRead >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;

        bool isWebP =
            extension == ".webp" &&
            bytesRead >= 12 &&
            header[0] == 0x52 &&
            header[1] == 0x49 &&
            header[2] == 0x46 &&
            header[3] == 0x46 &&
            header[8] == 0x57 &&
            header[9] == 0x45 &&
            header[10] == 0x42 &&
            header[11] == 0x50;

        return isJpeg || isPng || isWebP;
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "articles");

        Directory.CreateDirectory(folder);

        var extension = Path.GetExtension(image.FileName)
            .ToLowerInvariant();

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        await image.CopyToAsync(stream);

        return $"/uploads/articles/{fileName}";
    }

    private void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return;
        }

        var fileName = Path.GetFileName(imageUrl);

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "articles");

        var fullPath = Path.Combine(folder, fileName);

        try
        {
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
        catch (IOException)
        {
            // The article data remains saved.
        }
        catch (UnauthorizedAccessException)
        {
            // The article data remains saved.
        }
    }
}