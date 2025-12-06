using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure;
using RouteCraft.Infrastructure.Persistence;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. SERVİSLERİN EKLENMESİ (Builder)
// ==========================================

// Controller servisi (Senin yazdığın Controller'ların çalışması için şart)
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
// Swagger Ayarları (Kilit Butonu İçin)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "RouteCraft API", Version = "v1" });

    // Kilit Butonunu Tanımla
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // Kilit Butonunu Aktif Et
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// MediatR (CQRS pattern için)
builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(Assembly.Load("RouteCraft.Application")));

// Infrastructure services (Database, External APIs, etc.)
builder.Services.AddInfrastructure(builder.Configuration);



var app = builder.Build();

// ==========================================
// 2. UYGULAMA AYARLARI (Pipeline)
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Senin Controller'larını haritala (Route et)
app.MapControllers();

app.Run();