namespace Lexora.ViewModels;

public class AdminArticleListViewModel
{
    public List<ArticleItemViewModel> Articles { get; set; }
        = new();

    public int TotalArticles { get; set; }

    public int CurrentPage { get; set; } = 1;

    public int PageSize { get; set; } = 15;

    public int TotalPages =>
        (int)Math.Ceiling(
            TotalArticles / (double)PageSize);
}

public class ArticleItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }
}