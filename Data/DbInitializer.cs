using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMT.Web.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SMT.Web.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                return;   // DB has been seeded
            }

            // Create Roles
            string[] roles = new string[] { "Admin", "Manager", "Employee" };
            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create Admin
            var adminUser = new ApplicationUser
            {
                UserName = "admin@smt.com",
                Email = "admin@smt.com",
                FirstName = "System",
                LastName = "Admin",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");

            // Create Manager
            var managerUser = new ApplicationUser
            {
                UserName = "manager@smt.com",
                Email = "manager@smt.com",
                FirstName = "Project",
                LastName = "Manager",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(managerUser, "Manager123!");
            await userManager.AddToRoleAsync(managerUser, "Manager");

            // Create Employee 1
            var employee1 = new ApplicationUser
            {
                UserName = "john@smt.com",
                Email = "john@smt.com",
                FirstName = "John",
                LastName = "Doe",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(employee1, "Employee123!");
            await userManager.AddToRoleAsync(employee1, "Employee");

            // Create Employee 2
            var employee2 = new ApplicationUser
            {
                UserName = "jane@smt.com",
                Email = "jane@smt.com",
                FirstName = "Jane",
                LastName = "Smith",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(employee2, "Employee123!");
            await userManager.AddToRoleAsync(employee2, "Employee");

            // Seed Tasks
            var tasks = new SMTTask[]
            {
                new SMTTask
                {
                    Title = "Setup Project Structure",
                    Description = "Initialize the ASP.NET Core MVC project.",
                    DueDate = DateTime.UtcNow.AddDays(1),
                    Priority = TaskPriority.High,
                    Status = SMT.Web.Models.TaskStatus.Done,
                    AssignedToUserId = employee1.Id,
                    CreatedByUserId = managerUser.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new SMTTask
                {
                    Title = "Implement Authentication",
                    Description = "Setup Identity and Roles.",
                    DueDate = DateTime.UtcNow.AddDays(2),
                    Priority = TaskPriority.High,
                    Status = SMT.Web.Models.TaskStatus.InProgress,
                    AssignedToUserId = employee1.Id,
                    CreatedByUserId = managerUser.Id,
                    CreatedAt = DateTime.UtcNow
                },
                new SMTTask
                {
                    Title = "Design Dashboard",
                    Description = "Create responsive dashboard layout.",
                    DueDate = DateTime.UtcNow.AddDays(3),
                    Priority = TaskPriority.Medium,
                    Status = SMT.Web.Models.TaskStatus.ToDo,
                    AssignedToUserId = employee2.Id,
                    CreatedByUserId = managerUser.Id,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Tasks.AddRange(tasks);
            context.SaveChanges();
        }
    }
}
