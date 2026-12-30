using DAL;
using DAL.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BLL.Middlewares
{
    public static class DatabaseExtension
    {
        public static async Task PrepareDatabaseAsync(this IServiceProvider services, IConfiguration configuration)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BookstoreContext>();

            var isNew = !(await context.Database.GetAppliedMigrationsAsync()).Any();
            await context.Database.MigrateAsync();
            if (isNew)
            {
                SeedData.AddTo(context);
                await context.SaveChangesAsync();
            }

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                if ((await userManager.GetUsersInRoleAsync("Admin")).Count == 0)
                {
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger<BookstoreContext>>();
                    logger.LogWarning("Yönetici hesabı yok. Admin:Email ve Admin:Password ayarlarını girin (README'ye bakın).");
                }
                return;
            }

            // Mevcut hesabın e-posta adresi doğrulanmadığı için yetkisini değiştirmiyoruz.
            if (await userManager.FindByEmailAsync(email) != null) return;

            var admin = new IdentityUser { UserName = email, Email = email };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
            {
                result = await userManager.AddToRoleAsync(admin, "Admin");
            }
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Yönetici hesabı oluşturulamadı: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
