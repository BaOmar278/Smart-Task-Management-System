using SMT.Web.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMT.Web.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<SMTTask>> GetTasksAsync(ApplicationUser user, string userRole);
        Task<SMTTask?> GetTaskByIdAsync(int id);
        Task CreateTaskAsync(SMTTask task);
        Task UpdateTaskAsync(SMTTask task);
        Task DeleteTaskAsync(int id);
        Task UpdateTaskStatusAsync(int id, SMT.Web.Models.TaskStatus status);
        Task<IEnumerable<ApplicationUser>> GetEmployeesAsync();
    }
}
