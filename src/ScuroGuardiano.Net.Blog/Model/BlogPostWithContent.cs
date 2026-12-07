using System.Diagnostics.CodeAnalysis;

namespace ScuroGuardiano.Net.Blog.Model;

public class BlogPostWithContent : BlogPost
{
    [SetsRequiredMembers]
    public BlogPostWithContent(BlogPost blogPost, string renderedContent) : base(blogPost)
    {
        Content = renderedContent;
    }

    public string Content { get; set; }
}
