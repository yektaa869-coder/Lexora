namespace Lexora.ViewModels;

public class SearchPageViewModel
{
    public string Query { get; set; } = string.Empty;

    public List<ArticleCardViewModel> Results { get; set; } = new();

    public int CurrentPage { get; set; } = 1;

    public int PageSize { get; set; } = 12;

    public int TotalResults { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling(TotalResults / (double)PageSize);
}