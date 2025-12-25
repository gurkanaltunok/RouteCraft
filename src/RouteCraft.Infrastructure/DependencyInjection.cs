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
using Microsoft.AspNetCore.Identity;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Logging;

namespace RouteCraft.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Database Configuration
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.UseNetTopologySuite()));

        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // 2. Identity Configuration
        services.AddIdentity<AppUser, Role>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // 3. JWT Configuration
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
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role
                };
                
                // Add event handlers for debugging
                options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var loggerFactory = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>();
                        var logger = loggerFactory.CreateLogger("JwtBearer");
                        logger.LogError("JWT Authentication failed: {Error}", context.Exception.Message);
                        logger.LogError("Exception details: {Exception}", context.Exception.ToString());
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var loggerFactory = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>();
                        var logger = loggerFactory.CreateLogger("JwtBearer");
                        logger.LogInformation("JWT Token validated successfully. User: {User}, Claims: {Claims}",
                            context.Principal?.Identity?.Name,
                            string.Join(", ", context.Principal?.Claims.Select(c => $"{c.Type}={c.Value}") ?? Array.Empty<string>()));
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        var loggerFactory = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>();
                        var logger = loggerFactory.CreateLogger("JwtBearer");
                        logger.LogWarning("JWT Challenge triggered. Error: {Error}, ErrorDescription: {ErrorDescription}",
                            context.Error, context.ErrorDescription);
                        return Task.CompletedTask;
                    }
                };
            });

        // 4. Application Services
        
        // Identity Service
        services.AddScoped<IIdentityService, IdentityService>();

        // Community Module Services (ARTIK AKTİF!)
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IGroupCommentService, GroupCommentService>();

        // Core & AI Services
        services.AddScoped<IMapService, MapboxService>();
        services.AddScoped<IToxicityService, ToxicityService>();

        // 5. External APIs (Refit)
        services.AddRefitClient<IMapboxApi>()
            .ConfigureHttpClient(c => { c.BaseAddress = new Uri("https://api.mapbox.com"); });
            
        // Google Translation API (preferred)
        services.AddRefitClient<IGoogleTranslatorApi>()
            .ConfigureHttpClient(c => { c.BaseAddress = new Uri("https://translation.googleapis.com"); c.Timeout = TimeSpan.FromSeconds(30); });

        // Azure Translator API (fallback)
        services.AddRefitClient<IAzureTranslatorApi>()
            .ConfigureHttpClient(c => 
            { 
                var endpoint = configuration["AzureTranslator:Endpoint"] ?? "https://api.cognitive.microsofttranslator.com";
                // Remove trailing slash if present to avoid double slashes with Refit routes
                endpoint = endpoint.TrimEnd('/');
                c.BaseAddress = new Uri(endpoint);
            });

        services.AddRefitClient<IToxicBertApi>()
            .ConfigureHttpClient(c => { c.BaseAddress = new Uri("https://router.huggingface.co"); c.Timeout = TimeSpan.FromSeconds(60); });

        return services;
    }
}