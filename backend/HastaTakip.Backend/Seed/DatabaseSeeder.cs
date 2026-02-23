using HastaTakip.Backend.Data;
using HastaTakip.Backend.Data.Entities;
using HastaTakip.Backend.Enums;
using HastaTakip.Backend.Helpers;

namespace HastaTakip.Backend.Seed
{
    public class DatabaseSeeder
    {

        public static void Seed(HastaTakipDbContext context)
        {
            Console.WriteLine(">>> DATABASE SEED CALISTI <<<");

            if (context.Users.Any())
                return;

            var users = new List<User>
            {
                new User
                {
                    Username = "admin",
                    PasswordHash = PasswordHelper.Hash("admin123"),
                    Role = UserRole.Admin
                },
                new User
                {
                    Username = "doctor1",
                    PasswordHash = PasswordHelper.Hash("doctor123"),
                    Role = UserRole.Doctor
                },
                new User
                {
                    Username = "doctor2",
                    PasswordHash = PasswordHelper.Hash("doctor123"),
                    Role = UserRole.Doctor
                }
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}
