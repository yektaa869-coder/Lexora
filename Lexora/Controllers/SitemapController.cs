using System.Text;
using System.Xml.Linq;
using Lexora.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Controllers;

public class SitemapController : Controller
{
    private readonly ApplicationDbContext _context;

    public SitemapController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Index()
    {
        XNamespace ns =
            "http://www.sitemaps.org/schemas/sitemap/0.9";

        var urls = new List<string>();

        var homeUrl = Url.Action(
            "Index",
            "Home",
            values: null,
            protocol: Request.Scheme);

        if (!string.IsNullOrWhiteSpace(homeUrl))
        {
            urls.Add(homeUrl);
        }

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => c.Slug)
            .ToListAsync();

        foreach (var slug in categories)
        {
            var url = Url.Action(
                "Details",
                "Categories",
                new { slug },
                Request.Scheme);

            if (!string.IsNullOrWhiteSpace(url))
            {
                urls.Add(url);
            }
        }

        var articles = await _context.Articles
            .AsNoTracking()
            .Where(a => a.IsPublished)
            .Select(a => new
            {
                a.Slug,
                a.UpdatedAt,
                a.PublishedAt
            })
            .ToListAsync();

        var articleEntries = new List<XElement>();

        foreach (var article in articles)
        {
            var url = Url.Action(
                "Details",
                "Articles",
                new { slug = article.Slug },
                Request.Scheme);

            if (string.IsNullOrWhiteSpace(url))
            {
                continue;
            }

            var lastModified =
                article.UpdatedAt ?? article.PublishedAt;

            articleEntries.Add(
                new XElement(ns + "url",
                    new XElement(ns + "loc", url),
                    lastModified.HasValue
                        ? new XElement(
                            ns + "lastmod",
                            lastModified.Value
                                .ToUniversalTime()
                                .ToString("yyyy-MM-dd"))
                        : null
                )
            );
        }

        var document = new XDocument(
            new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(ns + "urlset",
                urls.Select(url =>
                    new XElement(ns + "url",
                        new XElement(ns + "loc", url)
                    )
                ),
                articleEntries
            )
        );

        return Content(
            document.ToString(SaveOptions.DisableFormatting),
            "application/xml",
            Encoding.UTF8);
    }
}
