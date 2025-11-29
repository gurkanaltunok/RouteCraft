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
builder.Services.AddSwaggerGen();

// MediatR (CQRS pattern için)
builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(Assembly.Load("RouteCraft.Application")));

// Infrastructure services (Database, External APIs, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// Identity (Kullanıcı Yönetimi)
builder.Services.AddIdentity<AppUser, Role>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    
    // User settings
    options.User.RequireUniqueEmail = true;
    
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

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

app.UseAuthorization();

// Senin Controller'larını haritala (Route et)
app.MapControllers();

app.Run();