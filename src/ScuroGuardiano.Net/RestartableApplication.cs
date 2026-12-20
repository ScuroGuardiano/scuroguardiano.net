using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.ResponseCompression;
using ScuroGuardiano.Net.Helpers;
using ScuroGuardiano.Net.Plugins;
using ScuroGuardiano.Phoenix;
using Serilog;
using StarFederation.Datastar.DependencyInjection;

namespace ScuroGuardiano.Net;

public class RestartableApplication
{
    [MemberNotNullWhen(true, nameof(_webApplication))]
    public bool IsActive => _webApplication is not null;

    private readonly PluginManager _pluginManager;

    private WebApplication? _webApplication;
    private readonly ILogger<RestartableApplication> _logger;
    private readonly string[] _args;
    private bool _restarting = false;

    public RestartableApplication(string[] args, PluginManager pluginManager, ILogger<RestartableApplication> logger)
    {
        _args = args.ToArray();
        _pluginManager = pluginManager;
        _logger = logger;
    }

    public void RequestSoftRestart()
    {
        var restarting = Interlocked.Exchange(ref _restarting, true);
        if (restarting)
        {
            return;
        }
        using (ExecutionContext.SuppressFlow())
        {
            _ = Task.Run(async () =>
            {
                await SoftShutdown();
                await CreateAndStart();
                Interlocked.Exchange(ref _restarting, false);
            });
        }
    }

    public async Task CreateAndStart()
    {
        if (IsActive)
        {
            throw new InvalidOperationException("Application has already been started");
        }

        _logger.LogInformation("Startuję aplikację...");

        await Configure();
        await Startup();
    }

    public async Task Configure()
    {
        var builder = WebApplication.CreateBuilder(_args);

        builder.Services.AddSingleton(_pluginManager);
        builder.Services.AddSingleton(this);

        builder.Services.AddSerilog();
        builder.Services.AddControllers();
        var mvcBuilder = builder.Services
            .AddRazorPages()
            .AddRazorOptions(options =>
            {
                options.AreaPageViewLocationFormats.Add("/Areas/{2}/{0}" + RazorViewEngine.ViewExtension);
            });

        foreach (var plugin in _pluginManager.Plugins)
        {
            _logger.LogInformation("Registering plugin {Plugin}...", plugin.GetType().FullName);

            builder.Services.AddSingleton(plugin.GetType(), plugin);
            builder.Services.AddKeyedSingleton(plugin, plugin.Identity.Id);
            await plugin.ConfigureAsync(builder.Services, builder.Configuration);
            mvcBuilder.AddApplicationPart(plugin.GetType().Assembly);

            _logger.LogInformation("Registered plugin {Plugin}", plugin.GetType().FullName);
        }

        builder.Services.AddDatastar();
        builder.Services.AddScoped<CustomRazorRenderer>();

        builder.Services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        builder.Services.Configure<RouteOptions>(options =>
        {
            options.LowercaseUrls = true;
        });

        builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        builder.Services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.SmallestSize;
        });

        _webApplication = builder.Build();
    }

    public async Task WaitForShutdown()
    {
        while (IsActive)
        {
            await _webApplication.WaitForShutdownAsync();
            await Task.Delay(TimeSpan.FromMicroseconds(1337));
            if (!_restarting)
            {
                return;
            }

            while (_restarting)
            {
                await Task.Delay(TimeSpan.FromMicroseconds(2137));
            }
        }
    }

    public async Task Startup()
    {
        if (_webApplication is null)
        {
            throw new InvalidOperationException("Application has not been build yet");
        }

        var app = _webApplication;

        app.UseSerilogRequestLogging();
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapRazorPages()
            .WithStaticAssets();
        app.MapControllers();

        foreach (var plugin in _pluginManager.Plugins)
        {
            await plugin.BeforeStartAsync(app.Services);
        }

        await app.StartAsync();
    }

    private async Task SoftShutdown()
    {
        _logger.LogInformation("Wyłączam WebApplication...");

        var application = Interlocked.Exchange(ref _webApplication, null);

        if (application is null)
        {
            return;
        }

        await application.StopAsync(TimeSpan.FromSeconds(30));
        await application.DisposeAsync();
        EvilSoftRestartCleanupHacks.PurgePropertyHelperStaticTypeCache();

        _logger.LogInformation("WebApplication wyłączona");
    }

    [DoesNotReturn]
    public async void RestartProcess()
    {
        try
        {
            _logger.LogInformation("Restartuję proces...");
            await SoftShutdown();
            if (!OperatingSystem.IsLinux())
            {
                throw new InvalidOperationException("Jebać OS bez execve");
            }
            SacrificialArson.Instance.SelfExecve();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fuck: {ExceptionMessage}", ex.ToString());
            Environment.Exit(1);
        }
    }
}
