using Microsoft.AspNetCore.Mvc;
using ScuroGuardiano.Net.Blog.Model;

namespace ScuroGuardiano.Net.Blog.Areas.Blog.Components.BlogPostListElement;

public class BlogPostListElementViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(BlogPost post, string language)
    {
        return View(new BlogPostListElementModel(post, language));
    }
}

public record BlogPostListElementModel(BlogPost Post, string Language);
