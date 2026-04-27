using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Ecommerce.Infrastructure.Persistence.Seed;

public static class DbInitializer
{
    public static async Task SeedAdminUser(AppDbContext context)
    {
        // اگر ادمین از قبل وجود دارد، هیچ کاری نکن
        if (await context.Users.AnyAsync(u => u.Role == "Admin"))
            return;

        // ساختن پسورد هش
        string adminPassword = "Admin123"; // رمز پیش‌فرض (برای رزومه اشکالی ندارد)
        string passwordHash = HashPassword(adminPassword);

        var admin = new User
        {
            Username = "admin",
            PasswordHash = passwordHash,
            Role = "Admin"
        };

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }

    // هش‌کردن پسورد
    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

}
