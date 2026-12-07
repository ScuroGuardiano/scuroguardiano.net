using Microsoft.AspNetCore.Mvc.RazorPages;
using ScuroGuardiano.Net.Blog.Model;
using ScuroGuardiano.Net.Blog.Services;

namespace ScuroGuardiano.Net.Blog.Areas.Blog.Pages;

internal class Post : PageModel
{
    private readonly BlogService _blogService;

    public Post(BlogIndexer blogIndexer, BlogService blogService)
    {
        _blogService = blogService;
    }

    public BlogPostWithContent? BlogPost { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGet(string lang, string slug)
    {
        var post = await _blogService.GetBlogPostWithContentAsync(slug);
        if (post is null)
        {
            HttpContext.Response.StatusCode = 404;
            ErrorMessage = $"Post {slug} nie istnieje";
        }

        BlogPost = post;
    }
}
