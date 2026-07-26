using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.Tags;
using TodoListApp.WebApi.Models.TodoTasks;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for task tags.
    /// </summary>
    [ApiController]
    [Route("api/tags")]
    [Authorize]
    public class TagController : ControllerBase
    {
        private readonly ITagDatabaseService tagService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TagController"/> class.
        /// </summary>
        public TagController(ITagDatabaseService tagService)
        {
            this.tagService = tagService;
        }

        /// <summary>
        /// Gets paginated tags available in the system.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TagModel>>> GetTagsAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size must be greater than zero.");
            }

            var tags = await this.tagService.GetTagsAsync(pageNumber, pageSize);

            return this.Ok(tags.Select(ToModel));
        }

        /// <summary>
        /// Gets paginated to-do tasks associated with a specific tag.
        /// </summary>
        [HttpGet("{tagId:int}/tasks")]
        public async Task<ActionResult<IReadOnlyCollection<TodoTaskModel>>> GetTasksByTagAsync(int tagId, string userId, int pageNumber = 1, int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest("User identifier is required.");
            }

            if (pageNumber <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size must be greater than zero.");
            }

            var tasks = await this.tagService.GetTasksByTagAsync(tagId, userId, pageNumber, pageSize);

            return this.Ok(tasks.Select(ToTaskModel));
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
    }
}
