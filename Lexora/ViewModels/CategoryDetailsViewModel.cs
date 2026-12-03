using Lexora.Models;

namespace Lexora.ViewModels;

public class CategoryDetailsViewModel
{
    public Category Category { get; set; } = null!;

    public List<ArticleCardViewModel> Articles { get; set; } = new();

    public int CurrentPage { get; set; } = 1;

    public int PageSize { get; set; } = 12;

    public int TotalResults { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling(TotalResults / (double)PageSize);
}
