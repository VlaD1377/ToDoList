using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.TodoTasks;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for searching to-do tasks.
    /// </summary>
    [ApiController]
    [Route("api/tasks/search")]
    [Authorize]
    public class TaskSearchController : ControllerBase
    {
        private readonly ITodoTaskDatabaseService taskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskSearchController"/> class.
        /// </summary>
        public TaskSearchController(ITodoTaskDatabaseService taskService)
        {
            this.taskService = taskService;
        }

        /// <summary>
        /// Searches tasks by specified criteria.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TodoTaskModel>>> SearchTasksAsync(
            string userId,
            string? title = null,
            DateTime? createdDate = null,
            DateTime? dueDate = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest("User identifier is required.");
            }

            if (pageNumber <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size must be greater than zero.");
            }

            var tasks = await this.taskService.SearchTasksAsync(
                userId,
                title,
                createdDate,
                dueDate,
                pageNumber,
                pageSize);

            return this.Ok(tasks.Select(ToModel));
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
