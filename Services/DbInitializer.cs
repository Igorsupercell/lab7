using lab7_1.DAL.Data;
using lab7_1.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace lab7_1.Services
{
    public static class DbInitializer
    {
        public static async Task Seed(ApplicationDbContext context,
                                      UserManager<ApplicationUser> userManager,
                                      RoleManager<IdentityRole> roleManager)
        {
            // применить миграции (создаст БД, если её ещё нет)
            await context.Database.MigrateAsync();

            // роль admin
            if (!await roleManager.RoleExistsAsync("admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("admin"));
            }

            // обычный пользователь
            if (await userManager.FindByEmailAsync("user@mail.ru") == null)
            {
                var user = new ApplicationUser
                {
                    Email = "user@mail.ru",
                    UserName = "user@mail.ru",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, "123456");
            }

            // администратор
            var admin = await userManager.FindByEmailAsync("admin@mail.ru");
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    Email = "admin@mail.ru",
                    UserName = "admin@mail.ru",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "123456");
                admin = await userManager.FindByEmailAsync("admin@mail.ru");
            }

            // назначить роль admin, если ещё не назначена
            if (admin != null && !await userManager.IsInRoleAsync(admin, "admin"))
            {
                await userManager.AddToRoleAsync(admin, "admin");
            }
        }
    }
}