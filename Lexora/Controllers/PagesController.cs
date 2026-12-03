
using Lexora.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Lexora.Controllers;

public class PagesController : Controller
{
    [HttpGet("/about")]
    public IActionResult About()
    {
        return Show("About");
    }

    [HttpGet("/editorial-policy")]
    public IActionResult EditorialPolicy()
    {
        return Show("EditorialPolicy");
    }

    [HttpGet("/fact-checking")]
    public IActionResult FactChecking()
    {
        return Show("FactChecking");
    }

    [HttpGet("/corrections")]
    public IActionResult Corrections()
    {
        return Show("Corrections");
    }

    [HttpGet("/faq")]
    public IActionResult FAQ()
    {
        return Show("FAQ");
    }

    [HttpGet("/disclaimer")]
    public IActionResult Disclaimer()
    {
        return Show("Disclaimer");
    }

    [HttpGet("/accessibility")]
    public IActionResult Accessibility()
    {
        return Show("Accessibility");
    }

    private IActionResult Show(string page)
    {
        var model = BuildPage(page);

        if (model == null)
            return NotFound();

        ViewData["Title"] = model.Title;
        ViewData["Description"] = model.Intro;

        return View(page, model);
    }

    private static StaticPageViewModel? BuildPage(string page)
    {
        return page switch
        {
            "About" => new StaticPageViewModel
            {
                Title = "About Lexora",
                Eyebrow = "GET TO KNOW US",
                Intro = "Discover more. Know better. Lexora is a knowledge platform built to make learning about our world more engaging.",
                Sections =
                {
                    new()
                    {
                        Heading = "Our Mission",
                        Content = "Our mission is to make useful knowledge easier to discover, understand and explore."
                    },
                    new()
                    {
                        Heading = "What We Cover",
                        Content = "Lexora explores nutrition, the human body, nature and the environment, and the universe."
                    },
                    new()
                    {
                        Heading = "Our Approach",
                        Content = "We aim to present information in a clear, organized and accessible way, while encouraging readers to explore topics further."
                    }
                }
            },

            "EditorialPolicy" => new StaticPageViewModel
            {
                Title = "Editorial Policy",
                Eyebrow = "OUR EDITORIAL VALUES",
                Intro = "Clear communication and responsible publishing are central to the Lexora experience.",
                Sections =
                {
                    new()
                    {
                        Heading = "Clarity",
                        Content = "Articles should use understandable language and explain unfamiliar concepts without unnecessary complexity."
                    },
                    new()
                    {
                        Heading = "Accuracy",
                        Content = "Scientific claims should be checked against reliable sources before publication."
                    },
                    new()
                    {
                        Heading = "Transparency",
                        Content = "Readers should be able to distinguish established information from uncertainty, interpretation or ongoing research."
                    },
                    new()
                    {
                        Heading = "Respect",
                        Content = "Our content should be informative, respectful and free from misleading headlines."
                    }
                }
            },

            "FactChecking" => new StaticPageViewModel
            {
                Title = "Fact Checking",
                Eyebrow = "RELIABLE KNOWLEDGE",
                Intro = "Scientific information deserves careful research and responsible presentation.",
                Sections =
                {
                    new()
                    {
                        Heading = "Source Selection",
                        Content = "When preparing scientific content, priority should be given to reputable scientific institutions, research publications and recognized educational sources."
                    },
                    new()
                    {
                        Heading = "Reviewing Claims",
                        Content = "Important claims should be compared with reliable references. A single unsupported statement should not be presented as an established scientific fact."
                    },
                    new()
                    {
                        Heading = "Research Limitations",
                        Content = "Scientific understanding can change. Where evidence is incomplete or debated, the article should communicate that uncertainty."
                    }
                }
            },

            "Corrections" => new StaticPageViewModel
            {
                Title = "Corrections",
                Eyebrow = "CONTINUOUS IMPROVEMENT",
                Intro = "Accuracy matters. Published content should be reviewed and corrected when necessary.",
                Sections =
                {
                    new()
                    {
                        Heading = "When Corrections Are Needed",
                        Content = "Factual errors, outdated information and misleading descriptions should be reviewed and corrected when identified."
                    },
                    new()
                    {
                        Heading = "How Corrections Should Be Handled",
                        Content = "Corrections should preserve the accuracy of the article and, when appropriate, explain what information was changed."
                    },
                    new()
                    {
                        Heading = "Reader Feedback",
                        Content = "Reader feedback can help identify unclear or potentially inaccurate information. A dedicated contact channel should be provided before the site launches publicly."
                    }
                }
            },

            "FAQ" => new StaticPageViewModel
            {
                Title = "Frequently Asked Questions",
                Eyebrow = "NEED TO KNOW",
                Intro = "A few answers to help you explore Lexora.",
                Sections =
                {
                    new()
                    {
                        Heading = "What is Lexora?",
                        Content = "Lexora is a knowledge and science content platform covering topics such as nutrition, the human body, nature and space."
                    },
                    new()
                    {
                        Heading = "Is Lexora free to use?",
                        Content = "The public articles are intended to be accessible to readers without a paid subscription."
                    },
                    new()
                    {
                        Heading = "Can I suggest a topic?",
                        Content = "Topic suggestions can help shape future content. A public contact channel will be added when available."
                    },
                    new()
                    {
                        Heading = "How often is new content published?",
                        Content = "New articles are published as content becomes available. Publication frequency may vary."
                    }
                }
            },

            "Disclaimer" => new StaticPageViewModel
            {
                Title = "Disclaimer",
                Eyebrow = "IMPORTANT INFORMATION",
                Intro = "Please keep the following information in mind when using educational content on Lexora.",
                Sections =
                {
                    new()
                    {
                        Heading = "Educational Purpose",
                        Content = "Lexora content is intended for general educational and informational purposes."
                    },
                    new()
                    {
                        Heading = "Health Information",
                        Content = "Articles about nutrition and the human body are not a substitute for professional medical advice, diagnosis or treatment."
                    },
                    new()
                    {
                        Heading = "Changing Information",
                        Content = "Scientific knowledge can develop over time. Readers should consult current and qualified sources when making important decisions."
                    }
                }
            },

            "Accessibility" => new StaticPageViewModel
            {
                Title = "Accessibility",
                Eyebrow = "ACCESS FOR EVERYONE",
                Intro = "Lexora aims to make its content comfortable and accessible to as many readers as possible.",
                Sections =
                {
                    new()
                    {
                        Heading = "Readable Content",
                        Content = "Pages should use clear headings, readable text and a consistent structure."
                    },
                    new()
                    {
                        Heading = "Keyboard Navigation",
                        Content = "Interactive elements should be usable with a keyboard wherever possible."
                    },
                    new()
                    {
                        Heading = "Images",
                        Content = "Meaningful images should include appropriate alternative text so their purpose can be understood by assistive technologies."
                    },
                    new()
                    {
                        Heading = "Continuous Improvement",
                        Content = "Accessibility should be considered and improved as the website develops."
                    }
                }
            },

            _ => null
        };
    }
}
