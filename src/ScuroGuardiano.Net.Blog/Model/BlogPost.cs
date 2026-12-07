using System.Diagnostics.CodeAnalysis;

namespace ScuroGuardiano.Net.Blog.Model;

public class BlogPost
{
    public BlogPost() {}

    /// <summary>
    /// Copy constructor for blog post
    /// </summary>
    /// <param name="blogPost"></param>
    [SetsRequiredMembers]
    public BlogPost(BlogPost blogPost)
    {
        Title = blogPost.Title;
        Slug = blogPost.Slug;
        FileName = blogPost.FileName;
        Tags = blogPost.Tags.ToArray();
        Description = blogPost.Description;
        CreatedAt = blogPost.CreatedAt;
        PublishedAt = blogPost.PublishedAt;
    }

    public required string Title { get; set; }
    public required string Slug { get; set; }
    public required string FileName { get; set; }
    public string[] Tags { get; set; } = [];

    public string? Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
}
