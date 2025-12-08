using Microsoft.AspNetCore.Identity;
using RouteCraft.Domain.Entities;

namespace RouteCraft.API.Data;

public static class SeedData
{
    public static async Task SeedAdminUser(UserManager<AppUser> userManager)
    {
        // Admin kullanıcısı var mı kontrol et
        var adminEmail = "admin@routecraft.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new AppUser
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true,
                IsActive = true
            };

            // Şifre: Admin123! (kurallara uygun: 8+ karakter, büyük/küçük harf, rakam, özel karakter)
            // Not: 123456 şifre kurallarına uymuyor, bu yüzden Admin123! kullanıyoruz
            var result = await userManager.CreateAsync(adminUser, "Admin123!");

            if (result.Succeeded)
            {
                Console.WriteLine("Admin kullanıcısı oluşturuldu!");
                Console.WriteLine($"Email: {adminEmail}");
                Console.WriteLine($"Kullanıcı Adı: admin");
                Console.WriteLine($"Şifre: Admin123!");
            }
            else
            {
                Console.WriteLine("Admin kullanıcısı oluşturulurken hata:");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"- {error.Description}");
                }
            }
        }
        else
        {
            Console.WriteLine("Admin kullanıcısı zaten mevcut.");
        }

        // Anonymous kullanıcı oluştur (giriş yapmadan rota oluşturmak için)
        var anonymousUser = await userManager.FindByNameAsync("anonymous");
        if (anonymousUser == null)
        {
            anonymousUser = new AppUser
            {
                UserName = "anonymous",
                Email = "anonymous@routecraft.com",
                EmailConfirmed = true,
                IsActive = true
            };

            // Anonymous kullanıcı için rastgele bir şifre (kullanılmayacak)
            var anonymousResult = await userManager.CreateAsync(anonymousUser, "Anonymous123!@#");
            if (anonymousResult.Succeeded)
            {
                Console.WriteLine("Anonymous kullanıcısı oluşturuldu!");
            }
        }
    }
}

