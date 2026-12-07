namespace ScuroGuardiano.Net.Blog.Model;

public class BlogPostFrontMatter
{
    public required string Title { get; set; }

    /// <summary>
    /// <para>
    /// Slug postu, opcjonalny, jeżeli nie zostanie podany to zostanie stworzony z tytułu.
    /// </para>
    /// <para>
    /// Slug jest przepuszczany i tak przez <see cref="Slugify.Slugifier"/>, w razie gdyby zawierał błędy.
    /// Używaj tylko wymienionych znaków aby uniknąć zmiany sluga:
    /// <ul>
    /// <li>małe litery ASCII</li>
    /// <li>cyfry</li>
    /// <li>myślniki <c>-</c></li>
    /// <li>żadnych innych znaków poza tymi wymienionymi, żadnych unicode, spacji, nawiasów etc.</li>
    /// <li>kilka myślników jednocześnie typu <c>---</c> zostanie zamienionych w jeden -> <c>-</c></li>
    /// </ul>
    /// </para>
    /// </summary>
    public string? Slug { get; set; }

    public string[] Tags { get; set; } = [];

    public string? Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
}
