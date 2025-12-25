using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Refit;
using RouteCraft.API.Data;
using RouteCraft.API.Services;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure;
using RouteCraft.Infrastructure.Persistence;
using RouteCraft.Infrastructure.Services.Mapbox;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();

// Swagger configuration with JWT support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "RouteCraft API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add Infrastructure Services (includes DbContext, Identity, JWT, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// Override Identity password settings (stricter for API)
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
});

// JWT configuration is handled in DependencyInjection.cs
// Configure authentication to return 401 for API endpoints instead of redirecting
builder.Services.Configure<Microsoft.AspNetCore.Authentication.AuthenticationOptions>(options =>
{
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
});

// CORS Configuration
builder.Services.AddCors(options =>
{
    var allowedOrigins = new List<string>
    {
        "http://localhost:3000",
        "http://localhost:3001"
    };
    
    // Azure deployment için environment variable'dan al
    var frontendUrl = builder.Configuration["FrontendUrl"];
    if (!string.IsNullOrEmpty(frontendUrl))
    {
        allowedOrigins.Add(frontendUrl);
    }
    
    // Production'da Azure Static Web Apps URL'i ekle (opsiyonel)
    if (builder.Environment.IsProduction())
    {
        // Bu değer Azure App Service Configuration'dan da gelebilir
        var azureFrontendUrl = builder.Configuration["AzureFrontendUrl"];
        if (!string.IsNullOrEmpty(azureFrontendUrl))
        {
            allowedOrigins.Add(azureFrontendUrl);
        }
    }
    
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins.ToArray())
              .AllowAnyHeader() // This includes Authorization header
              .AllowAnyMethod()
              .AllowCredentials()
              .WithExposedHeaders("*") // Expose all headers
              .SetPreflightMaxAge(TimeSpan.FromHours(1)); // Cache preflight for 1 hour
    });
});

// Add MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(RouteCraft.Application.AssemblyReference).Assembly);
});

// Application Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITravelPlanService, TravelPlanService>();

// Infrastructure Services - Email Service (not in DependencyInjection.cs)
builder.Services.AddScoped<RouteCraft.Application.Common.Interfaces.IEmailService, RouteCraft.Infrastructure.Services.EmailService>();

// Add HttpClient for external API calls
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable static files for uploaded images
var wwwrootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}

app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(wwwrootPath),
    RequestPath = ""
});

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

// Add logging middleware to see Authorization headers (after auth to see results)
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("=== API REQUEST ===");
        logger.LogInformation("Path: {Path}", context.Request.Path);
        logger.LogInformation("Method: {Method}", context.Request.Method);
        logger.LogInformation("Authorization: {AuthHeader}", 
            string.IsNullOrEmpty(authHeader) ? "MISSING" : authHeader.Substring(0, Math.Min(50, authHeader.Length)) + "...");
        
        await next();
        
        logger.LogInformation("Response Status: {StatusCode}", context.Response.StatusCode);
        if (context.Response.StatusCode == 401 || context.Response.StatusCode == 403)
        {
            logger.LogWarning("{StatusCode} response for: {Path}", context.Response.StatusCode, context.Request.Path);
        }
    }
    else
    {
        await next();
    }
});

app.MapControllers();

// Seed Admin User and Test Data
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await SeedData.SeedAdminUser(userManager, roleManager);
    await SeedData.SeedActivityTypes(dbContext);
    await SeedData.SeedTestUsersAndGroup(userManager, dbContext, roleManager);
}

app.Run();
