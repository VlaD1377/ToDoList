using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.Comments;
using TodoListApp.WebApp.Models.Tags;
using TodoListApp.WebApp.Models.TodoTasks;
using TodoListApp.WebApp.Models.Users;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for managing to-do tasks.
    /// </summary>
    [Authorize]
    public class TodoTaskController : AuthorizedController
    {
        private readonly ITodoTaskWebApiService taskService;
        private readonly ITagWebApiService tagService;
        private readonly ICommentWebApiService commentService;
        private readonly ITodoListAccessWebApiService accessService;
        private readonly IUserDisplayNameService userDisplayNameService;
        private readonly UserManager<ApplicationUser> userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
        /// </summary>
        public TodoTaskController(
            ITodoTaskWebApiService taskService,
            ITagWebApiService tagService,
            ICommentWebApiService commentService,
            ITodoListAccessWebApiService accessService,
            IUserDisplayNameService userDisplayNameService,
            UserManager<ApplicationUser> userManager)
        {
            this.taskService = taskService;
            this.tagService = tagService;
            this.commentService = commentService;
            this.accessService = accessService;
            this.userDisplayNameService = userDisplayNameService;
            this.userManager = userManager;
        }

        /// <summary>
        /// Shows tasks from the specified to-do list.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(int todoListId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var rights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!rights.CanView)
            {
                return this.Forbid();
            }

            var tasks = await this.taskService.GetTasksAsync(todoListId);

            var models = tasks.Select(ToModel).ToList();

            this.ViewBag.UserDisplayNames = this.userDisplayNameService.GetDisplayNames(
                tasks.Select(task => task.AssigneeUserId),
                this.CurrentUserId);

            this.ViewBag.TodoListId = todoListId;
            this.ViewBag.AccessRights = rights;

            return this.View(models);
        }

        /// <summary>
        /// Shows task details.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int todoListId, int taskId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanView)
            {
                return this.Forbid();
            }

            var task = await this.taskService.GetTaskAsync(todoListId, taskId);

            if (task is null)
            {
                return this.NotFound();
            }

            var tags = await this.tagService.GetTaskTagsAsync(todoListId, taskId);
            this.ViewBag.Tags = tags
                .Select(tag => new TagModel
                {
                    Id = tag.Id,
                    Name = tag.Name,
                })
                .ToList();

            var comments = await this.commentService.GetCommentsAsync(todoListId, taskId);

            this.ViewBag.Comments = comments
                .Select(comment => new CommentModel
                {
                    Id = comment.Id,
                    TodoTaskId = comment.TodoTaskId,
                    Text = comment.Text,
                    CreatedAt = comment.CreatedAt,
                    AuthorUserId = comment.AuthorUserId,
                })
                .ToList();

            var userIds = comments
                .Select(comment => comment.AuthorUserId)
                .Append(task.AssigneeUserId);

            this.ViewBag.UserDisplayNames = this.userDisplayNameService.GetDisplayNames(userIds, this.CurrentUserId);

            this.ViewBag.AccessRights = accessRights;
            this.ViewBag.CurrentUserId = this.CurrentUserId;

            return this.View(ToModel(task));
        }

        /// <summary>
        /// Shows the create task page.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create(int todoListId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanManageTasks)
            {
                return this.Forbid();
            }

            return this.View(new TodoTaskModel
            {
                TodoListId = todoListId,
                Status = TodoTaskStatus.NotStarted,
            });
        }

        /// <summary>
        /// Creates a new task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int todoListId, TodoTaskModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanManageTasks)
            {
                return this.Forbid();
            }

            if (!this.ModelState.IsValid)
            {
                model.TodoListId = todoListId;
                return this.View(model);
            }

            model.AssigneeUserId = this.CurrentUserId;

            await this.taskService.CreateTaskAsync(todoListId, ToTodoTask(model));

            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }

        /// <summary>
        /// Shows the edit task page.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int todoListId, int taskId, string? returnPath)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanManageTasks)
            {
                return this.Forbid();
            }

            var task = await this.taskService.GetTaskAsync(todoListId, taskId);

            if (task is null)
            {
                return this.NotFound();
            }

            var tags = await this.tagService.GetTaskTagsAsync(todoListId, taskId);

            this.ViewBag.Tags = tags
                .Select(tag => new TagModel
                {
                    Id = tag.Id,
                    Name = tag.Name,
                })
                .ToList();

            var comments = await this.commentService.GetCommentsAsync(todoListId, taskId);

            this.ViewBag.Comments = comments
                .Select(comment => new CommentModel
                {
                    Id = comment.Id,
                    TodoTaskId = comment.TodoTaskId,
                    Text = comment.Text,
                    CreatedAt = comment.CreatedAt,
                    AuthorUserId = comment.AuthorUserId,
                })
                .ToList();

            this.ViewBag.Users = this.GetUserSelectionModels();

            this.ViewBag.ReturnPath = returnPath;

            return this.View(ToModel(task));
        }

        /// <summary>
        /// Updates an existing task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int todoListId, int taskId, TodoTaskModel model, string? returnPath)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanManageTasks)
            {
                return this.Forbid();
            }

            if (!this.ModelState.IsValid)
            {
                model.TodoListId = todoListId;
                model.Id = taskId;
                this.ViewBag.Users = this.GetUserSelectionModels();
                this.ViewBag.ReturnPath = returnPath;
                return this.View(model);
            }

            await this.taskService.UpdateTaskAsync(todoListId, taskId, ToTodoTask(model));

            if (!string.IsNullOrWhiteSpace(returnPath) && this.Url.IsLocalUrl(returnPath))
            {
                return this.LocalRedirect(returnPath);
            }

            return this.RedirectToAction(nameof(this.Details), new { todoListId, taskId });
        }

        /// <summary>
        /// Shows the delete task confirmation page.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int todoListId, int taskId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanManageTasks)
            {
                return this.Forbid();
            }

            var task = await this.taskService.GetTaskAsync(todoListId, taskId);

            if (task is null)
            {
                return this.NotFound();
            }

            return this.View(ToModel(task));
        }

        /// <summary>
        /// Deletes an existing task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int todoListId, int taskId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            if (!accessRights.CanManageTasks)
            {
                return this.Forbid();
            }

            await this.taskService.DeleteTaskAsync(todoListId, taskId);

            return this.RedirectToAction(nameof(this.Index), new { todoListId });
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
        /// Maps a <see cref="TodoTaskModel"/> to a <see cref="TodoTask"/> class.
        /// </summary>
        private static TodoTask ToTodoTask(TodoTaskModel model)
        {
            return new TodoTask
            {
                Id = model.Id,
                TodoListId = model.TodoListId,
                Title = model.Title,
                Description = model.Description,
                CreatedAt = model.CreatedAt,
                DueDate = model.DueDate,
                Status = model.Status,
                AssigneeUserId = model.AssigneeUserId ?? string.Empty,
            };
        }

        private List<UserSelectionModel> GetUserSelectionModels()
        {
            return this.userManager.Users
                .OrderBy(user => user.Email)
                .Select(user => new UserSelectionModel
                {
                    Id = user.Id,
                    DisplayName = user.Email ?? user.UserName ?? user.Id,
                })
                .ToList();
        }
    }
}
