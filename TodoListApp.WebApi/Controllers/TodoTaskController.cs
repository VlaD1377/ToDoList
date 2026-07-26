using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.TodoTasks;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for managing to-do tasks.
    /// </summary>
    [ApiController]
    [Route("api/todolists/{todoListId:int}/tasks")]
    [Authorize]
    public class TodoTaskController : ControllerBase
    {
        private readonly ITodoTaskDatabaseService taskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
        /// </summary>
        public TodoTaskController(ITodoTaskDatabaseService taskService)
        {
            this.taskService = taskService;
        }

        /// <summary>
        /// Gets paginated tasks from the specified to-do list.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TodoTaskModel>>> GetTasksAsync(int todoListId, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size must be greater than zero.");
            }

            var tasks = await this.taskService.GetTasksAsync(todoListId, pageNumber, pageSize);
            return this.Ok(tasks.Select(ToModel));
        }

        /// <summary>
        /// Gets a task by identifier.
        /// </summary>
        [HttpGet("{taskId:int}")]
        public async Task<ActionResult<TodoTaskModel>> GetTaskAsync(int todoListId, int taskId)
        {
            var task = await this.taskService.GetTaskAsync(todoListId, taskId);

            if (task is null)
            {
                return this.NotFound();
            }

            return this.Ok(ToModel(task));
        }

        /// <summary>
        /// Creates a new task in the specified to-do list.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TodoTaskModel>> CreateTaskAsync(int todoListId, TodoTaskInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var task = await this.taskService.CreateTaskAsync(todoListId, ToTodoTask(model));

            return this.Created(new Uri($"api/todolists/{task.Id}", UriKind.Relative), ToModel(task));
        }

        /// <summary>
        /// Updates an existing task.
        /// </summary>
        [HttpPut("{taskId:int}")]
        public async Task<IActionResult> UpdateTaskAsync(int todoListId, int taskId, TodoTaskInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var task = ToTodoTask(model);
            task.Id = taskId;
            task.TodoListId = todoListId;

            var updated = await this.taskService.UpdateTaskAsync(todoListId, taskId, task);

            if (!updated)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }

        /// <summary>
        /// Deletes an existing task.
        /// </summary>
        [HttpDelete("{taskId:int}")]
        public async Task<IActionResult> DeleteTaskAsync(int todoListId, int taskId)
        {
            var deleted = await this.taskService.DeleteTaskAsync(todoListId, taskId);

            if (!deleted)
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

        /// <summary>
        /// Maps a <see cref="TodoTaskInputModel"/> to a <see cref="TodoTask"/> class.
        /// </summary>
        private static TodoTask ToTodoTask(TodoTaskInputModel model)
        {
            return new TodoTask
            {
                Title = model.Title,
                Description = model.Description,
                DueDate = model.DueDate,
                Status = model.Status,
                AssigneeUserId = model.AssigneeUserId ?? string.Empty,
            };
        }
    }
}
