using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.Tags;
using TodoListApp.WebApp.Models.TodoTasks;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for tags.
    /// </summary>
    [Authorize]
    public class TagController : AuthorizedController
    {
        private readonly ITagWebApiService tagService;
        private readonly ITodoListAccessWebApiService accessService;
        private readonly IUserDisplayNameService userDisplayNameService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TagController"/> class.
        /// </summary>
        public TagController(
            ITagWebApiService tagService,
            ITodoListAccessWebApiService accessService,
            IUserDisplayNameService userDisplayNameService)
        {
            this.tagService = tagService;
            this.accessService = accessService;
            this.userDisplayNameService = userDisplayNameService;
        }

        /// <summary>
        /// Shows all tags.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tags = await this.tagService.GetTagsAsync();

            var models = tags.Select(ToModel).ToList();

            return this.View(models);
        }

        /// <summary>
        /// Shows tasks tagged with the specified tag.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Tasks(int tagId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var tasks = await this.tagService.GetTasksByTagAsync(tagId, this.CurrentUserId);

            var models = tasks.Select(ToTaskModel).ToList();

            this.ViewBag.TagId = tagId;
            this.ViewBag.UserDisplayNames = this.userDisplayNameService.GetDisplayNames(
                tasks.Select(task => task.AssigneeUserId),
                this.CurrentUserId);

            return this.View(models);
        }

        /// <summary>
        /// Adds a tag to specific task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTag(int todoListId, int taskId, string tagName)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            if (!await this.CanManageTasksAsync(todoListId))
            {
                return this.Forbid();
            }

            if (!string.IsNullOrWhiteSpace(tagName))
            {
                await this.tagService.AddTagToTaskAsync(todoListId, taskId, new Tag
                {
                    Name = tagName,
                });
            }

            return this.RedirectToAction("Edit", "TodoTask", new { todoListId, taskId });
        }

        /// <summary>
        /// Deletes an existing tag from specific task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveTag(int todoListId, int taskId, int tagId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            if (!await this.CanManageTasksAsync(todoListId))
            {
                return this.Forbid();
            }

            await this.tagService.RemoveTagFromTaskAsync(todoListId, taskId, tagId);

            return this.RedirectToAction("Details", "TodoTask", new { todoListId, taskId });
        }

        /// <summary>
        /// Maps a <see cref="Tag"/> to a <see cref="TagModel"/> class.
        /// </summary>
        private static TagModel ToModel(Tag tag)
        {
            return new TagModel
            {
                Id = tag.Id,
                Name = tag.Name,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoTask"/> to a <see cref="TodoTaskModel"/> class.
        /// </summary>
        private static TodoTaskModel ToTaskModel(TodoTask task)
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

        private async Task<bool> CanManageTasksAsync(int todoListId)
        {
            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            return accessRights.CanManageTasks;
        }
    }
}
