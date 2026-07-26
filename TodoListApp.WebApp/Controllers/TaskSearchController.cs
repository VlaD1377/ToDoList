using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.TodoTasks;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for task search.
    /// </summary>
    [Authorize]
    public class TaskSearchController : AuthorizedController
    {
        private readonly ITodoTaskWebApiService taskService;
        private readonly IUserDisplayNameService userDisplayNameService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskSearchController"/> class.
        /// </summary>
        public TaskSearchController(ITodoTaskWebApiService taskService, IUserDisplayNameService userDisplayNameService)
        {
            this.taskService = taskService;
            this.userDisplayNameService = userDisplayNameService;
        }

        /// <summary>
        /// Shows the task search page and search results.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(string? title = null, DateTime? createdDate = null, DateTime? dueDate = null)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            IReadOnlyCollection<TodoTaskModel> models = new List<TodoTaskModel>();

            if (HasSearchCriteria(title, createdDate, dueDate))
            {
                var tasks = await this.taskService.SearchTasksAsync(this.CurrentUserId, title, createdDate, dueDate);

                models = tasks.Select(ToModel).ToList();

                this.ViewBag.UserDisplayNames = this.userDisplayNameService.GetDisplayNames(
                    tasks.Select(task => task.AssigneeUserId),
                    this.CurrentUserId);
            }

            this.ViewBag.TitleCriteria = title;
            this.ViewBag.CreatedDateCriteria = createdDate;
            this.ViewBag.DueDateCriteria = dueDate;

            return this.View(models);
        }

        /// <summary>
        /// Determines whether any search criteria are provided.
        /// </summary>
        private static bool HasSearchCriteria(string? title, DateTime? createdDate, DateTime? dueDate)
        {
            return !string.IsNullOrWhiteSpace(title) || createdDate.HasValue || dueDate.HasValue;
        }

        /// <summary>
        /// Maps a <see cref="TodoTask"/> to a <see cref="TodoTaskModel"/>.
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
