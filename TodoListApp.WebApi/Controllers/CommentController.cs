using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.Comments;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for task comments.
    /// </summary>
    [ApiController]
    [Route("api/todolists/{todoListId:int}/tasks/{taskId:int}/comments")]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentDatabaseService commentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentController"/> class.
        /// </summary>
        public CommentController(ICommentDatabaseService commentService)
        {
            this.commentService = commentService;
        }

        /// <summary>
        /// Gets all comments associated with a specific to-do task.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<CommentModel>>> GetCommentsAsync(int todoListId, int taskId)
        {
            var comments = await this.commentService.GetCommentsAsync(todoListId, taskId);

            return this.Ok(comments.Select(ToModel));
        }

        /// <summary>
        /// Adds a new comment to a specific to-do task.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CommentModel>> AddCommentAsync(int todoListId, int taskId, CommentInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var comment = await this.commentService.AddCommentAsync(todoListId, taskId, ToComment(model));

            return this.Created(
                new Uri($"api/todolists/{todoListId}/tasks/{taskId}/comments/{comment.Id}", UriKind.Relative),
                ToModel(comment));
        }

        /// <summary>
        /// Updates an existing comment on a specific to-do task.
        /// </summary>
        [HttpPut("{commentId:int}")]
        public async Task<IActionResult> UpdateCommentAsync(int todoListId, int taskId, int commentId, CommentInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var updated = await this.commentService.UpdateCommentAsync(todoListId, taskId, commentId, ToComment(model));

            return updated ? this.NoContent() : this.NotFound();
        }

        /// <summary>
        /// Deletes a specific comment from a to-do task.
        /// </summary>
        [HttpDelete("{commentId:int}")]
        public async Task<IActionResult> DeleteCommentAsync(int todoListId, int taskId, int commentId)
        {
            var deleted = await this.commentService.DeleteCommentAsync(todoListId, taskId, commentId);

            return deleted ? this.NoContent() : this.NotFound();
        }

        /// <summary>
        /// Maps a <see cref="Comment"/> to a <see cref="CommentModel"/> class.
        /// </summary>
        private static CommentModel ToModel(Comment comment)
        {
            return new CommentModel
            {
                Id = comment.Id,
                TodoTaskId = comment.TodoTaskId,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                AuthorUserId = comment.AuthorUserId,
            };
        }

        /// <summary>
        /// Maps a <see cref="CommentInputModel"/> to a <see cref="Comment"/> class.
        /// </summary>
        private static Comment ToComment(CommentInputModel model)
        {
            return new Comment
            {
                Text = model.Text,
                AuthorUserId = model.AuthorUserId ?? string.Empty,
            };
        }
    }
}
