using Microsoft.EntityFrameworkCore;
using SMT.Web.Data;
using SMT.Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SMT.Web.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SMTTask>> GetTasksAsync(ApplicationUser user, string userRole)
        {
            var query = _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.CreatedByUser)
                .AsQueryable();

            if (userRole == "Employee")
            {
                // Employees see only their tasks
                query = query.Where(t => t.AssignedToUserId == user.Id);
            }
            // Admin and Manager see all tasks

            return await query.OrderByDescending(t => t.DueDate).ToListAsync();
        }

        public async Task<SMTTask?> GetTaskByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.CreatedByUser)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateTaskAsync(SMTTask task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(SMTTask task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateTaskStatusAsync(int id, SMT.Web.Models.TaskStatus status)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                task.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ApplicationUser>> GetEmployeesAsync()
        {
            // Ideally we filter by Role, but for now getting all users is okay or we join with roles
            // For simplicity in this scope, returning all users. 
            // Better approach: Join UserRoles.
            
            // To be strictly correct let's just return all users so Admin/Manager can pick anyone.
            return await _context.Users.ToListAsync();
        }
    }
}
