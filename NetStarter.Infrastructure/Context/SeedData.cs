using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetStarter.Domain.Entities;
using NetStarter.Infrastructure.Identity;

namespace NetStarter.Infrastructure.Context;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
        var context = serviceProvider.GetRequiredService<AppDbContext>();

        string[] roles = ["Admin", "Editor"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = "admin@netstarter.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true,
                CreatedDate = DateTime.UtcNow
            };

            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        if (!await context.Set<Language>().AnyAsync())
        {
            context.Set<Language>().AddRange(
                new Language { Code = "tr", Name = "Türkçe", IsDefault = true, IsActive = true },
                new Language { Code = "en", Name = "English", IsDefault = false, IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Set<Setting>().AnyAsync())
        {
            context.Set<Setting>().AddRange(
                new Setting { Key = "site_title", Value = "NetStarter", Group = "General", Description = "Site başlığı" },
                new Setting { Key = "site_description", Value = "", Group = "General", Description = "Site açıklaması (meta description)" },
                new Setting { Key = "logo_url", Value = "", Group = "General", Description = "Site logosu URL" },
                new Setting { Key = "favicon_url", Value = "", Group = "General", Description = "Favicon URL" },

                new Setting { Key = "phone", Value = "", Group = "Contact", Description = "İletişim telefon numarası" },
                new Setting { Key = "email", Value = "", Group = "Contact", Description = "İletişim e-posta adresi" },
                new Setting { Key = "address", Value = "", Group = "Contact", Description = "Adres bilgisi" },

                new Setting { Key = "facebook_url", Value = "", Group = "Social", Description = "Facebook sayfa URL" },
                new Setting { Key = "instagram_url", Value = "", Group = "Social", Description = "Instagram profil URL" },
                new Setting { Key = "twitter_url", Value = "", Group = "Social", Description = "Twitter (X) profil URL" },
                new Setting { Key = "linkedin_url", Value = "", Group = "Social", Description = "LinkedIn şirket/profil URL" },
                new Setting { Key = "youtube_url", Value = "", Group = "Social", Description = "YouTube kanal URL" }
            );
            await context.SaveChangesAsync();
        }
    }
}
