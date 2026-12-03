using Lexora.Data;
using Lexora.Models;
using Lexora.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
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
            .OrderBy(c => c.Name)
            .Select(c => new CategoryAdminItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                IsActive = c.IsActive,
                ArticleCount = c.Articles.Count()
            })
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AdminCategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdminCategoryFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Slug = model.Slug?.Trim() ?? string.Empty;

        if (await _context.Categories.AnyAsync(
            c => c.Slug == model.Slug))
        {
            ModelState.AddModelError(
                nameof(model.Slug),
                "This slug is already in use.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category
        {
            Name = model.Name,
            Slug = model.Slug,
            Description = model.Description?.Trim(),
            IsActive = model.IsActive
        };

        _context.Categories.Add(category);

        await _context.SaveChangesAsync();

        TempData["Success"] = "Category created successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return NotFound();
        }

        var model = new AdminCategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            IsActive = category.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        AdminCategoryFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return NotFound();
        }

        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Slug = model.Slug?.Trim() ?? string.Empty;

        if (await _context.Categories.AnyAsync(
            c => c.Slug == model.Slug && c.Id != id))
        {
            ModelState.AddModelError(
                nameof(model.Slug),
                "This slug is already in use.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        category.Name = model.Name;
        category.Slug = model.Slug;
        category.Description = model.Description?.Trim();
        category.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Category updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Articles)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        if (category.Articles.Any())
        {
            TempData["Error"] =
                "This category cannot be deleted because it contains articles.";

            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync();

        TempData["Success"] = "Category deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}

public class CategoryAdminItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public int ArticleCount { get; set; }
}