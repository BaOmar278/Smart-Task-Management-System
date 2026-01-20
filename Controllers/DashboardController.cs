using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMT.Web.Data;
using SMT.Web.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SMT.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tasks = await _context.Tasks.Include(t => t.AssignedToUser).ToListAsync();
            var totalTasks = tasks.Count;
            var todoTasks = tasks.Count(t => t.Status == SMT.Web.Models.TaskStatus.ToDo);
            var inProgressTasks = tasks.Count(t => t.Status == SMT.Web.Models.TaskStatus.InProgress);
            var doneTasks = tasks.Count(t => t.Status == SMT.Web.Models.TaskStatus.Done);

            ViewBag.TotalTasks = totalTasks;
            ViewBag.ToDo = todoTasks;
            ViewBag.InProgress = inProgressTasks;
            ViewBag.Done = doneTasks;

            // Recent Tasks
            ViewBag.RecentTasks = tasks.OrderByDescending(t => t.CreatedAt).Take(5).ToList();

            return View();
        }
    }
}
