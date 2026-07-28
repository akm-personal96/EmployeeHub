using EmployeeHub.Domain.Entities;
using EmployeeHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EmployeeHub.Infrastructure.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Departments.AnyAsync())
        {
            return;
        }

        var engineering = new Department { Name = "Engineering", Description = "Engineering department" };
        var hr = new Department { Name = "HR", Description = "HR department" };
        var finance = new Department { Name = "Finance", Description = "Finance department" };
        context.Departments.AddRange(engineering, hr, finance);

        var adminRole = new Role { Name = "Admin", Description = "Administrator" };
        var employeeRole = new Role { Name = "Employee", Description = "Employee" };
        context.Roles.AddRange(adminRole, employeeRole);

        var adminUser = new User
        {
            FirstName = "System",
            LastName = "Admin",
            Email = "admin@employeehub.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = adminRole
        };

        context.Users.Add(adminUser);

        context.Employees.Add(new Employee { FirstName = "John", LastName = "Doe", Email = "john@employeehub.com", Department = engineering, Role = employeeRole });
        context.Employees.Add(new Employee { FirstName = "Jane", LastName = "Smith", Email = "jane@employeehub.com", Department = hr, Role = employeeRole });

        await context.SaveChangesAsync();
    }
}
