using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.TodoTasks;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for assigned tasks.
    /// </summary>
    [Authorize]
    public class AssignedTaskController : AuthorizedController
    {
        private readonly ITodoTaskWebApiService taskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignedTaskController"/> class.
        /// </summary>
        public AssignedTaskController(ITodoTaskWebApiService taskService)
        {
            this.taskService = taskService;
        }

        /// <summary>
        /// Shows tasks assigned to the current user.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(TodoTaskStatus? status = null, string? sortBy = null)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var tasks = await this.taskService.GetAssignedTasksAsync(this.CurrentUserId, status, sortBy);

            var models = tasks.Select(ToModel).ToList();

            this.ViewBag.SelectedStatus = status;
            this.ViewBag.SelectedSortBy = sortBy;

            return this.View(models);
        }

        /// <summary>
        /// Changes task status from the assigned task list.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int taskId, TodoTaskStatus status)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            await this.taskService.UpdateTaskStatusAsync(taskId, status);

            return this.RedirectToAction(nameof(this.Index));
        }

        /// <summary>
        /// Maps a <see cref="TodoTask"/> to a <see cref="TodoTaskModel"/> class.
        /// </summary>
        private static TodoTaskModel ToModel(TodoTask task)
        {
            return new TodoTaskModel
            {
                Id = task.Id,
                TodoListId = task.TodoListId,
                TodoListTitle = task.TodoListTitle,
                Title = task.Title,
                Description = task.Description,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate,
                Status = task.Status,
                AssigneeUserId = task.AssigneeUserId,
            };
        }
    }
}
