using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lexora.ViewModels;

public class AdminArticleFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Article title is required.")]
    [StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Slug is required.")]
    [StringLength(180)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Use lowercase English letters, numbers and hyphens.")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(350)]
    public string? Excerpt { get; set; }

    [Required(ErrorMessage = "Article content is required.")]
    public string Content { get; set; } = string.Empty;

    [StringLength(65)]
    public string? MetaTitle { get; set; }

    [StringLength(160)]
    public string? MetaDescription { get; set; }

    public IFormFile? FeaturedImage { get; set; }

    public string? ExistingImageUrl { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
    public int CategoryId { get; set; }

    public bool IsPublished { get; set; }

    public List<SelectListItem> Categories { get; set; } = new();
}