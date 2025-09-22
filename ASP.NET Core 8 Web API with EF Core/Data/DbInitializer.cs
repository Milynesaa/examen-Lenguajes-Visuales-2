using Microsoft.AspNetCore.Identity;
using ASP_NET_Core_8_Web_API_with_EF_Core.Models; // Ajustar namespace real
using System.Linq;

namespace ASP_NET_Core_8_Web_API_with_EF_Core.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                var hasher = new PasswordHasher<User>();
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@example.com",
                    Role = "Admin"
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin123$");
                context.Users.Add(admin);
                context.SaveChanges();
            }
        }
    }
}
