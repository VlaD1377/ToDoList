using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.TodoLists;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for managing to-do lists.
    /// </summary>
    [ApiController]
    [Route("api/todolists")]
    [Authorize]
    public class TodoListController : ControllerBase
    {
        private readonly ITodoListDatabaseService todoListService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListController"/> class.
        /// </summary>
        public TodoListController(ITodoListDatabaseService todoListService)
        {
            this.todoListService = todoListService;
        }

        /// <summary>
        /// Gets paginated to-do lists.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TodoListModel>>> GetTodoListsAsync(
            string userId,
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

            var todoLists = await this.todoListService.GetTodoListsAsync(userId, pageNumber, pageSize);
            return this.Ok(todoLists.Select(ToModel));
        }

        /// <summary>
        /// Gets a to-do list by identifier.
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TodoListModel>> GetTodoListAsync(int id)
        {
            var todoList = await this.todoListService.GetTodoListAsync(id);

            if (todoList is null)
            {
                return this.NotFound();
            }

            return this.Ok(ToModel(todoList));
        }

        /// <summary>
        /// Creates a new to-do list.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TodoListModel>> CreateTodoListAsync(string userId, TodoListInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest("User identifier is required.");
            }

            var todoList = ToTodoList(model);
            todoList.OwnerUserId = userId;

            var createdTodoList = await this.todoListService.CreateTodoListAsync(todoList);

            return this.Created(new Uri($"api/todolists/{createdTodoList.Id}", UriKind.Relative), ToModel(createdTodoList));
        }

        /// <summary>
        /// Updates an existing to-do list.
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTodoListAsync(int id, TodoListInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var updated = await this.todoListService.UpdateTodoListAsync(id, ToTodoList(model));

            if (!updated)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }

        /// <summary>
        /// Deletes an existing to-do list.
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTodoListAsync(int id)
        {
            var deleted = await this.todoListService.DeleteTodoListAsync(id);

            if (!deleted)
            {
                return this.NotFound();
            }

            return this.NoContent();
        }

        /// <summary>
        /// Maps a <see cref="TodoList"/> to a <see cref="TodoListModel"/> class.
        /// </summary>
        private static TodoListModel ToModel(TodoList todoList)
        {
            return new TodoListModel
            {
                Id = todoList.Id,
                Title = todoList.Title,
                Description = todoList.Description,
                OwnerUserId = todoList.OwnerUserId,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoListInputModel"/> to a <see cref="TodoList"/> class.
        /// </summary>
        private static TodoList ToTodoList(TodoListInputModel model)
        {
            return new TodoList
            {
                Title = model.Title,
                Description = model.Description,
            };
        }
    }
}
