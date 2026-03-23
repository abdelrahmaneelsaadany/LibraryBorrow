using Microsoft.AspNetCore.Identity;

namespace LibraryBorrow.Service
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1- إضافة الأدوار (Admin, Member) لو مش موجودة
            string[] roleNames = { "Admin", "Member" };


            // هنا بيشيك ان ف الرولز ال م عملنها ولا لا عشان لو م موجوده يعملها 
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2- إضافة Admin User افتراضي
            string adminEmail = "admin@gmail.com";
            string adminPassword = "Admin@123";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail, // هنا اليوزرنيم عادي يبقي هو هو الايميل ده المتعارف عليه 
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
