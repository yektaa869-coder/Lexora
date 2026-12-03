
namespace Lexora.ViewModels;

public class StaticPageViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Eyebrow { get; set; } = string.Empty;

    public string Intro { get; set; } = string.Empty;

    public List<StaticPageSectionViewModel> Sections { get; set; }
        = new();
}

public class StaticPageSectionViewModel
{
    public string Heading { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
}
