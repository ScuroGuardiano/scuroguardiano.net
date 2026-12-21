using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ScuroGuardiano.Net.Blog.Model;

namespace ScuroGuardiano.Net.Blog.Services;

internal class BlogService
{
    private readonly ILogger<BlogService> _logger;
    private BlogOptions _options;
    private readonly BlogIndexer _blogIndexer;
    private readonly MarkdownParser _markdownParser;

    public BlogService(ILogger<BlogService> logger, IOptionsSnapshot<BlogOptions> options, BlogIndexer blogIndexer, MarkdownParser markdownParser)
    {
        _logger = logger;
        _options = options.Value;
        _blogIndexer = blogIndexer;
        _markdownParser = markdownParser;
    }

    public IReadOnlyList<BlogPost> ListBlogPosts()
    {
        return _blogIndexer.Posts.Values
            .OrderByDescending(p => p.CreatedAt)
            .ToArray();
    }

    public async Task<BlogPostWithContent?> GetBlogPostWithContentAsync(string slug)
    {
        var post = _blogIndexer.Posts.GetValueOrDefault(slug.ToLowerInvariant());

        if (post is null)
        {
            return null;
        }

        var markdown = await File.ReadAllTextAsync(Path.Join(_options.PostsDirectory, post.FileName));
        var html = _markdownParser.RenderToHtml(markdown, links =>
        {
            foreach (var link in links)
            {
                if (link is { IsImage: true, Url: {} url } && !url.StartsWith('/'))
                {
                    link.Url = $"/blog/{slug}/{url}";
                }
            }
        });

        return new BlogPostWithContent(post, html);
    }
}
