
namespace Lexora.ViewModels;

public class ArticleCardViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Excerpt { get; set; }

    public string? FeaturedImageUrl { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public DateTime? PublishedAt { get; set; }
}
