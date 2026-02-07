using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Models;

namespace TaskManagementApp.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tasks
        public async Task<IActionResult> Index(string searchString, string statusFilter, DateTime? dueDateFilter)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["StatusFilter"] = statusFilter;
            ViewData["DueDateFilter"] = dueDateFilter;

            var tasks = from t in _context.Tasks
                        select t;

            // Search by title or description
            if (!string.IsNullOrEmpty(searchString))
            {
                tasks = tasks.Where(t => t.TaskTitle.Contains(searchString) 
                                      || t.TaskDescription.Contains(searchString));
            }

            // Filter by status
            if (!string.IsNullOrEmpty(statusFilter))
            {
                tasks = tasks.Where(t => t.TaskStatus == statusFilter);
            }

            // Filter by due date
            if (dueDateFilter.HasValue)
            {
                tasks = tasks.Where(t => t.TaskDueDate.Date == dueDateFilter.Value.Date);
            }

            return View(await tasks.OrderByDescending(t => t.LastUpdatedOn).ToListAsync());
        }

        // GET: Tasks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks
                .FirstOrDefaultAsync(m => m.TaskId == id);
            
            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }

        // GET: Tasks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TaskTitle,TaskDescription,TaskDueDate,TaskStatus,Remarks")] TaskItem taskItem)
        {
            if (ModelState.IsValid)
            {
                // Set audit fields
                taskItem.CreatedOn = DateTime.Now;
                taskItem.LastUpdatedOn = DateTime.Now;
                taskItem.CreatedByName = "Current User"; // Replace with actual user from authentication
                taskItem.CreatedByUserId = "USER001"; // Replace with actual user ID
                taskItem.LastUpdatedByName = "Current User";
                taskItem.LastUpdatedByUserId = "USER001";

                _context.Add(taskItem);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Task created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem == null)
            {
                return NotFound();
            }
            return View(taskItem);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TaskId,TaskTitle,TaskDescription,TaskDueDate,TaskStatus,Remarks,CreatedOn,CreatedByName,CreatedByUserId")] TaskItem taskItem)
        {
            if (id != taskItem.TaskId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update audit fields
                    taskItem.LastUpdatedOn = DateTime.Now;
                    taskItem.LastUpdatedByName = "Current User"; // Replace with actual user
                    taskItem.LastUpdatedByUserId = "USER001"; // Replace with actual user ID

                    _context.Update(taskItem);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Task updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskItemExists(taskItem.TaskId))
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
            return View(taskItem);
        }

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks
                .FirstOrDefaultAsync(m => m.TaskId == id);
            
            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem != null)
            {
                _context.Tasks.Remove(taskItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Task deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TaskItemExists(int id)
        {
            return _context.Tasks.Any(e => e.TaskId == id);
        }

        // API endpoint for getting task statistics
        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {
            var stats = new
            {
                TotalTasks = await _context.Tasks.CountAsync(),
                PendingTasks = await _context.Tasks.CountAsync(t => t.TaskStatus == "Pending"),
                InProgressTasks = await _context.Tasks.CountAsync(t => t.TaskStatus == "In Progress"),
                CompletedTasks = await _context.Tasks.CountAsync(t => t.TaskStatus == "Completed"),
                OverdueTasks = await _context.Tasks.CountAsync(t => t.TaskDueDate < DateTime.Now && t.TaskStatus != "Completed")
            };

            return Json(stats);
        }
    }
}
