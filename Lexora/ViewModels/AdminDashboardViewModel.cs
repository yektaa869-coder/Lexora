namespace Lexora.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalArticles { get; set; }

    public int PublishedArticles { get; set; }

    public int DraftArticles { get; set; }

    public int TotalCategories { get; set; }

    public int TotalUsers { get; set; }

    public List<ArticleCardViewModel> RecentArticles { get; set; }
        = new();
}