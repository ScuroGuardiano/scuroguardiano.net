using Microsoft.AspNetCore.Mvc.RazorPages;
using ScuroGuardiano.Net.Blog.Model;
using ScuroGuardiano.Net.Blog.Services;

namespace ScuroGuardiano.Net.Blog.Areas.Blog.Pages;

internal class BlogIndexModel : PageModel
{
    private readonly BlogIndexer _blogIndexer;

    public IReadOnlyList<BlogPost> Posts { get; private set; } = [];

    public BlogIndexModel(BlogIndexer blogIndexer)
    {
        _blogIndexer = blogIndexer;
    }

    public void OnGet()
    {
        Posts = _blogIndexer.Posts
            .Select(kv => kv.Value)
            .OrderByDescending(post => post.CreatedAt)
            .ToArray();
    }
}
