using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ScuroGuardiano.ChrootFileProvider.AspNetCore;
using ScuroGuardiano.Net.Abstractions;
using ScuroGuardiano.Net.Blog.BackgroundJobs;
using ScuroGuardiano.Net.Blog.Services;
using ScuroGuardiano.Slugify;

namespace ScuroGuardiano.Net.Blog;

public class Plugin : AbstractPlugin
{
    public override PluginIdentity Identity { get; } = new("ScuroGuardiano.Net.Blog", "1.0.0", "Blog", "Mój blog");

    public override Task ConfigureAsync(IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton<FileExtensionContentTypeProvider>();

        services.AddOptions<BlogOptions>()
            .BindConfiguration(BlogOptions.Section)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<MarkdownParserOptions>()
            .BindConfiguration(MarkdownParserOptions.Section)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<MarkdownParser>();
        services.AddSingleton<BlogIndexer>();
        services.AddSingleton(new SlugifierBuilder()
            .CollapseReplacement()
            .Build()
        );

        services.AddScoped<BlogService>();

        services.AddHostedService<BlogDirectoryWatcher>();

        return Task.CompletedTask;
    }

    public override async Task BeforeStartAsync(WebApplication app)
    {
        var services = app.Services;

        var blogPostsDirectory = services.GetRequiredService<IOptions<BlogOptions>>().Value.PostsDirectory;
        if (!Directory.Exists(blogPostsDirectory))
        {
            Directory.CreateDirectory(blogPostsDirectory);
        }

        var blogIndexer = services.GetRequiredService<BlogIndexer>();
        await blogIndexer.IndexAsync();


        var chrootFileProvider = ChrootFileProvider.ChrootFileProvider.Create(Path.Join(blogPostsDirectory, "public"));
        var lifetime = services.GetRequiredService<IHostApplicationLifetime>();
        lifetime.ApplicationStopped.Register(chrootFileProvider.Dispose);

        app.MapGet("/blog/{lang:regex(^(pl|en)$)}/{slug}", (string slug) =>
        {
            // TODO: trzeba zrobić redirect dla wszystkich aktualnych postów na mojej oryginalnej, angularowej stronie
            return Results.Redirect($"/blog/{slug}", permanent: true);
        });

        app.UseChrootStaticFiles(Path.Join(blogPostsDirectory, "public"), "/blog");
    }

    public override IEnumerable<MenuEntry> MenuEntries
    {
        get
        {
            yield return new MenuEntry.AspPage("Blog", "Index", "Blog");
        }
    }
}
