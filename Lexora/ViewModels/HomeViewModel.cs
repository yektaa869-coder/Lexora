
using Lexora.Models;

namespace Lexora.ViewModels;

public class HomeViewModel
{
    public List<ArticleCardViewModel> LatestArticles { get; set; }
        = new();

    public List<Category> Categories { get; set; }
        = new();
}
