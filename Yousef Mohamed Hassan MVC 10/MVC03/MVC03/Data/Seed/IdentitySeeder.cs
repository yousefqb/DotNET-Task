using Microsoft.AspNetCore.Identity;

namespace MVC03.Data.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Requirement: add to Roles >> Admin and Moderator
            string[] roles = { "Admin", "Moderator" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed default Admin user: admin / Admin123!
            var defaultAdmin = await userManager.FindByNameAsync("admin");
            if (defaultAdmin == null)
            {
                defaultAdmin = new IdentityUser
                {
                    UserName = "admin",
                    Email = "admin@depi.com",
                    EmailConfirmed = true
                };

                var createAdmin = await userManager.CreateAsync(defaultAdmin, "Admin123!");
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(defaultAdmin, "Admin");
                }
            }

            // Seed default Moderator user: moderator / Mod123!
            var defaultMod = await userManager.FindByNameAsync("moderator");
            if (defaultMod == null)
            {
                defaultMod = new IdentityUser
                {
                    UserName = "moderator",
                    Email = "moderator@depi.com",
                    EmailConfirmed = true
                };

                var createMod = await userManager.CreateAsync(defaultMod, "Mod123!");
                if (createMod.Succeeded)
                {
                    await userManager.AddToRoleAsync(defaultMod, "Moderator");
                }
            }
        }
    }
}
