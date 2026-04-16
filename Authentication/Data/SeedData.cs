using Microsoft.AspNetCore.Identity;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        RoleManager<IdentityRole> roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        UserManager<IdentityUser> userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string adminEmail = "admin@example.com";
        string password = "Admin1238*";

        // Create Admin role
        bool roleExists = await roleManager.RoleExistsAsync("Admin");
        if (!roleExists)
        {
            IdentityRole role = new IdentityRole("Admin");
            await roleManager.CreateAsync(role);
        }

        IdentityUser user = await userManager.FindByEmailAsync(adminEmail);

        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            IdentityResult createUserResult = await userManager.CreateAsync(user, password);

            if (createUserResult.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Admin");
            }
        }
    }
}