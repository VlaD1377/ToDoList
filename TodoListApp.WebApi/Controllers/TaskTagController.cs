using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.Tags;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for task tags.
    /// </summary>
    [ApiController]
    [Route("api/todolists/{todoListId:int}/tasks/{taskId:int}/tags")]
    [Authorize]
    public class TaskTagController : ControllerBase
    {
        private readonly ITagDatabaseService tagService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskTagController"/> class.
        /// </summary>
        public TaskTagController(ITagDatabaseService tagService)
        {
            this.tagService = tagService;
        }

        /// <summary>
        /// Gets all tags associated with a specific to-do task.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TagModel>>> GetTaskTagsAsync(int todoListId, int taskId)
        {
            var tags = await this.tagService.GetTaskTagsAsync(todoListId, taskId);

            return this.Ok(tags.Select(ToModel));
        }

        /// <summary>
        /// Adds a tag to a specific to-do task.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TagModel>> AddTagToTaskAsync(int todoListId, int taskId, TagInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var tag = await this.tagService.AddTagToTaskAsync(todoListId, taskId, model.Name);

            return this.Created(new Uri($"api/todolists/{todoListId}/tasks/{taskId}/tags/{tag.Id}", UriKind.Relative), ToModel(tag));
        }

        /// <summary>
        /// Removes a tag from a specific to-do task.
        /// </summary>
        [HttpDelete("{tagId:int}")]
        public async Task<IActionResult> RemoveTagFromTaskAsync(int todoListId, int taskId, int tagId)
        {
            var removed = await this.tagService.RemoveTagFromTaskAsync(todoListId, taskId, tagId);

            return removed ? this.NoContent() : this.NotFound();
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
    }
}
