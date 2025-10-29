using Microsoft.AspNetCore.Identity;
using QRProject.Models;

namespace QRProject.Seeds
{
    public static class PermissionSeed
    {
        public static async Task Seed(RoleManager<AppRole> roleManager)
        {
            var hasSuperAdminRole = await roleManager.RoleExistsAsync("SuperAdmin");
            var hasAdviceRole = await roleManager.RoleExistsAsync("Danisma");
            var hasAdminRole = await roleManager.RoleExistsAsync("Admin");

            if (!hasAdminRole)
            {
                await roleManager.CreateAsync(new() { Name = "Admin" });
            }
            if (!hasAdviceRole)
            {
                await roleManager.CreateAsync(new() { Name = "Danisma" });
            }
            if (!hasSuperAdminRole)
            {
                await roleManager.CreateAsync(new() { Name = "SuperAdmin" });
            }
        }
    }
}
