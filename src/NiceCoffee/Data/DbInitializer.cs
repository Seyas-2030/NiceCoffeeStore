using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NiceCoffee.Models.Entities;

namespace NiceCoffee.Data;

/// <summary>
/// Seeds the database with initial roles, admin user (from configuration/secrets), and sample menu items.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Create roles
        string[] roles = ["Admin", "Customer"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }

        // Seed admin user only if configured in User Secrets / Environment Variables
        var adminEmail = configuration["AdminSeed:Email"];
        var adminPassword = configuration["AdminSeed:Password"];

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "مدير النظام",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                    logger.LogInformation("Created admin user: {Email}", adminEmail);
                }
                else
                {
                    logger.LogError("Failed to create admin: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
        else
        {
            logger.LogWarning("AdminSeed:Email or AdminSeed:Password not configured in User Secrets / Environment Variables. Skipping admin seed.");
        }

        // Seed menu items
        if (!await context.MenuItems.AnyAsync())
        {
            context.MenuItems.AddRange(
                new MenuItem
                {
                    Name = "إسبريسو",
                    Price = 3,
                    Category = MenuCategory.Hot,
                    Description = "قهوة إسبريسو كلاسيكية غنية ومركزة",
                    ImageUrl = "/img/AS.jpg"
                },
                new MenuItem
                {
                    Name = "لاتيه",
                    Price = 5,
                    Category = MenuCategory.Hot,
                    Description = "إسبريسو مع حليب مبخر ناعم",
                    ImageUrl = "/img/FLATC.jpg"
                },
                new MenuItem
                {
                    Name = "كابتشينو",
                    Price = 5,
                    Category = MenuCategory.Hot,
                    Description = "إسبريسو مع رغوة حليب كثيفة",
                    ImageUrl = "/img/SAC.jpg"
                },
                new MenuItem
                {
                    Name = "موكا مثلجة",
                    Price = 6,
                    Category = MenuCategory.Cold,
                    Description = "إسبريسو بارد مع شوكولاتة وحليب مبرد",
                    ImageUrl = "/img/MOCHAC.jpg"
                },
                new MenuItem
                {
                    Name = "أمريكانو",
                    Price = 4,
                    Category = MenuCategory.Specialty,
                    Description = "إسبريسو مختص مخفف بالماء الساخن",
                    ImageUrl = "/img/AMC.jpg"
                },
                new MenuItem
                {
                    Name = "قهوة تركية",
                    Price = 3,
                    Category = MenuCategory.Hot,
                    Description = "قهوة تقليدية مطحونة ناعماً ومغلية",
                    ImageUrl = "/img/T.jpg"
                }
            );

            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} menu items", 6);
        }
    }
}
