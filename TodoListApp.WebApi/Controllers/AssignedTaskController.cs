using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.TodoTasks;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for assigned tasks.
    /// </summary>
    [ApiController]
    [Route("api/tasks/assigned")]
    [Authorize]
    public class AssignedTaskController : ControllerBase
    {
        private readonly ITodoTaskDatabaseService taskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignedTaskController"/> class.
        /// </summary>
        public AssignedTaskController(ITodoTaskDatabaseService taskService)
        {
            this.taskService = taskService;
        }

        /// <summary>
        /// Gets tasks assigned to the current user.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TodoTaskModel>>> GetAssignedTasksAsync(
            string assigneeUserId,
            TodoTaskStatus? status = null,
            string? sortBy = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(assigneeUserId))
            {
                return this.BadRequest("Assignee user identifier is required.");
            }

            if (pageNumber <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size must be greater than zero.");
            }

            var tasks = await this.taskService.GetAssignedTasksAsync(
                assigneeUserId,
                status,
                sortBy,
                pageNumber,
                pageSize);

            return this.Ok(tasks.Select(ToModel));
        }

        /// <summary>
        /// Updates the task status.
        /// </summary>
        [HttpPut("{taskId:int}/status")]
        public async Task<IActionResult> UpdateTaskStatusAsync(int taskId, TodoTaskStatus status)
        {
            var updated = await this.taskService.UpdateTaskStatusAsync(taskId, status);

            if (!updated)
            {
                return this.NotFound();
            }

            return this.NoContent();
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
