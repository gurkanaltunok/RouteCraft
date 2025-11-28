using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Infrastructure.Persistence;
using RouteCraft.Infrastructure.Services.AI;
using RouteCraft.Infrastructure.Services.Mapbox;

namespace RouteCraft.Infrastructure;

/// <summary>
/// Dependency Injection configuration for Infrastructure layer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers all Infrastructure layer services to the DI container
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Database Configuration
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    // Enable NetTopologySuite for spatial data
                    sqlOptions.UseNetTopologySuite();
                }));

        // Register IApplicationDbContext
        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // Mapbox API Configuration with Refit
        services.AddRefitClient<IMapboxApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri("https://api.mapbox.com");
                c.Timeout = TimeSpan.FromSeconds(30);
            });

        // Azure Translator API Configuration with Refit
        services.AddRefitClient<IAzureTranslatorApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(configuration["AzureTranslator:Endpoint"] 
                    ?? "https://api.cognitive.microsofttranslator.com/");
                c.Timeout = TimeSpan.FromSeconds(30);
            });

        // HuggingFace ToxicBERT API Configuration with Refit
        services.AddRefitClient<IToxicBertApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri("https://api-inference.huggingface.co");
                c.Timeout = TimeSpan.FromSeconds(60); // ML inference can take longer
            });

        // Application Services
        services.AddScoped<IMapService, MapboxService>();
        services.AddScoped<IToxicityService, ToxicityService>();

        return services;
    }
}

