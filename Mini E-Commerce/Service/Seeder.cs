using Mini_E_Commerce.Models;
using System.Text;

namespace Mini_E_Commerce.Service
{
    public static class Seeder
    {
        public static async Task SeedAdminAsync(AppDbContext context)
        {
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                var admin = new User
                {
                    FullName = "Super Admin",
                    Email = "admin@gmail.com",
                    PasswordHash = HashPassword("Admin123"), // لازم تكون نفس الطريقة اللي بتعمل بيها AuthService
                    Role = "Admin"
                };

                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }

        private static string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }

}
