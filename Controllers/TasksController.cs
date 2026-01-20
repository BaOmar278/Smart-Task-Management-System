using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMT.Web.Models;
using SMT.Web.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SMT.Web.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TasksController(ITaskService taskService, UserManager<ApplicationUser> userManager)
        {
            _taskService = taskService;
            _userManager = userManager;
        }

        // GET: Tasks
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var roles = await _userManager.GetRolesAsync(user);
            var userRole = roles.FirstOrDefault() ?? "Employee";

            var tasks = await _taskService.GetTasksAsync(user, userRole);
            return View(tasks);
        }

        // GET: Tasks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var task = await _taskService.GetTaskByIdAsync(id.Value);
            if (task == null) return NotFound();

            return View(task);
        }

        // GET: Tasks/Create
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create()
        {
            var employees = await _taskService.GetEmployeesAsync();
            ViewData["AssignedToUserId"] = new SelectList(employees, "Id", "FullName");
            return View();
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([Bind("Title,Description,DueDate,Priority,Status,AssignedToUserId")] SMTTask task)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                task.CreatedByUserId = user.Id;
                task.CreatedAt = DateTime.UtcNow;

                await _taskService.CreateTaskAsync(task);
                return RedirectToAction(nameof(Index));
            }
            var employees = await _taskService.GetEmployeesAsync();
            ViewData["AssignedToUserId"] = new SelectList(employees, "Id", "FullName", task.AssignedToUserId);
            return View(task);
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var task = await _taskService.GetTaskByIdAsync(id.Value);
            if (task == null) return NotFound();

            // Check permissions
            if (User.IsInRole("Employee") && task.AssignedToUserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            var employees = await _taskService.GetEmployeesAsync();
            ViewData["AssignedToUserId"] = new SelectList(employees, "Id", "FullName", task.AssignedToUserId);
            return View(task);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DueDate,Priority,Status,AssignedToUserId,CreatedByUserId,CreatedAt")] SMTTask task)
        {
            if (id != task.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    task.UpdatedAt = DateTime.UtcNow;
                    await _taskService.UpdateTaskAsync(task);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (await _taskService.GetTaskByIdAsync(task.Id) == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            var employees = await _taskService.GetEmployeesAsync();
            ViewData["AssignedToUserId"] = new SelectList(employees, "Id", "FullName", task.AssignedToUserId);
            return View(task);
        }

        // GET: Tasks/Delete/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var task = await _taskService.GetTaskByIdAsync(id.Value);
            if (task == null) return NotFound();

            return View(task);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _taskService.DeleteTaskAsync(id);
            return RedirectToAction(nameof(Index));
        }
        
        // POST: Tasks/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, SMT.Web.Models.TaskStatus status)
        {
             await _taskService.UpdateTaskStatusAsync(id, status);
             return RedirectToAction(nameof(Index));
        }
    }
}
