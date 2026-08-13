using Microsoft.AspNetCore.Identity;
using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.Seed
{
    // Uygulama açılırken rolleri ve iki yönetici hesabını oluşturur.
    // SuperAdmin = her şeye erişir (rol atama dahil)
    // Admin      = yönetir ama rol atayamaz
    // Rolsüz kullanıcı = sıradan kullanıcı (mesaj, profil, forum)
    public static class IdentityDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            // 1) Roller — sadece iki yönetim rolü var, "Member" yok
            string[] roles = { "SuperAdmin", "Admin" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2) SuperAdmin hesabı
            await CreateUserWithRole(userManager,
                userName: "superadmin",
                email: "superadmin@notika.com",
                name: "Süper",
                surname: "Yönetici",
                password: "SuperAdmin123!",
                role: "SuperAdmin");

            // 3) Admin hesabı
            await CreateUserWithRole(userManager,
                userName: "admin",
                email: "admin@notika.com",
                name: "Sistem",
                surname: "Yöneticisi",
                password: "Admin123!",
                role: "Admin");
        }

        // Tekrarı önlemek için ortak yardımcı metot
        private static async Task CreateUserWithRole(
            UserManager<AppUser> userManager,
            string userName, string email, string name,
            string surname, string password, string role)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing == null)
            {
                var user = new AppUser
                {
                    UserName = userName,
                    Email = email,
                    Name = name,
                    Surname = surname,
                    City = "İstanbul",
                    EmailConfirmed = true,
                    IsActive = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}