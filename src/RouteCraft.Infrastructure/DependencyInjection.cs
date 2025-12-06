using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Infrastructure.Persistence;
using RouteCraft.Infrastructure.Services;
using RouteCraft.Infrastructure.Services.AI;
using RouteCraft.Infrastructure.Services.Mapbox;

// --- YENİ EKLENEN KÜTÜPHANELER (JWT ve Identity İçin) ---
using Microsoft.AspNetCore.Identity;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
        // =========================================================
        // 1. DATABASE CONFIGURATION (Mevcut)
        // =========================================================
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.UseNetTopologySuite();
                }));

        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // =========================================================
        // 2. IDENTITY CONFIGURATION (YENİ EKLENDİ)
        // =========================================================
        services.AddIdentity<AppUser, Role>(options =>
        {
            // Şifre kuralları (Geliştirme aşaması için biraz esnek bıraktım)
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // =========================================================
        // 3. JWT AUTHENTICATION CONFIGURATION (YENİ EKLENDİ)
        // =========================================================
        var jwtSettings = new JwtSettings();
        configuration.Bind(JwtSettings.SectionName, jwtSettings);
        services.AddSingleton(Options.Create(jwtSettings));

        services.AddAuthentication(defaultScheme: JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
                };
            });

        // =========================================================
        // 4. APPLICATION SERVICES
        // =========================================================
        
        // Identity Auth Service (YENİ)
        services.AddScoped<IIdentityService, IdentityService>();

        // Community Module Services (Senin Eklediklerin - MEVCUT)
        //services.AddScoped<IGroupService, GroupService>();
        //services.AddScoped<IGroupCommentService, GroupCommentService>();

        // Core Infrastructure Services (Main'den Gelenler - MEVCUT)
        services.AddScoped<IMapService, MapboxService>();
        services.AddScoped<IToxicityService, ToxicityService>();

        // =========================================================
        // 5. EXTERNAL API CLIENTS (Refit - MEVCUT)
        // =========================================================

        // Mapbox API Configuration
        services.AddRefitClient<IMapboxApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri("https://api.mapbox.com");
                c.Timeout = TimeSpan.FromSeconds(30);
            });

        // Azure Translator API Configuration
        services.AddRefitClient<IAzureTranslatorApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(configuration["AzureTranslator:Endpoint"] 
                    ?? "https://api.cognitive.microsofttranslator.com/");
                c.Timeout = TimeSpan.FromSeconds(30);
            });

        // HuggingFace ToxicBERT API Configuration
        services.AddRefitClient<IToxicBertApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri("https://api-inference.huggingface.co");
                c.Timeout = TimeSpan.FromSeconds(60);
            });

        return services;
    }
}