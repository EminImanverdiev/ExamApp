using ExamApp.Models;
using ExamApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamApp.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public async Task<IActionResult> Index(string? sortBy, string? sortOrder)
        {
            var tasks = await _taskService.GetAllSortedAsync(sortBy, sortOrder);

            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;

            return View(tasks);
        }

        public IActionResult Create()
        {
            return View(new TaskItem());
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            var result = await _taskService.CreateAsync(task);

            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View(task);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TaskItem task)
        {
            var result = await _taskService.UpdateAsync(task);

            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View(task);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }
    }
}
