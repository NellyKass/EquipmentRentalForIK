using EquipmentRental.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Data.Seeding
{
    public class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // 1. Проверяваме дали вече има роли, ако не - добавяме ги
            if (!await context.Roles.AnyAsync())
            {
                var adminRole = new Role { Name = "Admin" };
                var userRole = new Role { Name = "User" };

                await context.Roles.AddRangeAsync(adminRole, userRole);
                await context.SaveChangesAsync();
            }

            // Вземаме ID-тата на ролите
            var adminRoleId = (await context.Roles.FirstAsync(r => r.Name == "Admin")).Id;
            var userRoleId = (await context.Roles.FirstAsync(r => r.Name == "User")).Id;

            // 2. Проверяваме дали има потребители
            if (!await context.Users.AnyAsync())
            {
                var users = new List<User>
    {
        new User
        {
            UserName = "admin",
            Email = "admin@equipment.bg", // Добавяме имейл
            Password = "admin123",
            FirstName = "System",
            LastName = "Administrator",
            RoleId = adminRoleId
        },
        new User
        {
            UserName = "ivan",
            Email = "ivan.ivanov@mail.com", // Добавяме имейл
            Password = "user123",
            FirstName = "Ivan",
            LastName = "Ivanov",
            RoleId = userRoleId
        }
    };

                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }
        } 
    
    }
}
