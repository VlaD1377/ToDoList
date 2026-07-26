using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.Comments;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for task comments.
    /// </summary>
    [Authorize]
    public class CommentController : AuthorizedController
    {
        private readonly ICommentWebApiService commentService;
        private readonly ITodoListAccessWebApiService accessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentController"/> class.
        /// </summary>
        public CommentController(ICommentWebApiService commentService, ITodoListAccessWebApiService accessService)
        {
            this.commentService = commentService;
            this.accessService = accessService;
        }

        /// <summary>
        /// Adds a new comment to a specific to-do task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int todoListId, int taskId, string text)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            if (!await this.CanManageTasksAsync(todoListId))
            {
                return this.Forbid();
            }

            if (!string.IsNullOrWhiteSpace(text))
            {
                await this.commentService.AddCommentAsync(todoListId, taskId, new Comment
                {
                    Text = text,
                    AuthorUserId = this.CurrentUserId,
                });
            }

            return this.RedirectToAction("Edit", "TodoTask", new { todoListId, taskId });
        }

        /// <summary>
        /// Displays the edit page for a specific comment.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int todoListId, int taskId, int commentId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var comment = await this.GetCommentAsync(todoListId, taskId, commentId);

            if (comment is null)
            {
                return this.NotFound();
            }

            if (!this.IsCommentAuthor(comment))
            {
                return this.Forbid();
            }

            return this.View(ToModel(comment));
        }

        /// <summary>
        /// Updates an existing comment based on the submitted model.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int todoListId, int taskId, int commentId, CommentModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var comment = await this.GetCommentAsync(todoListId, taskId, commentId);

            if (comment is null)
            {
                return this.NotFound();
            }

            if (!this.IsCommentAuthor(comment))
            {
                return this.Forbid();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.commentService.UpdateCommentAsync(todoListId, taskId, commentId, new Comment
            {
                Id = commentId,
                TodoTaskId = taskId,
                Text = model.Text,
                CreatedAt = comment.CreatedAt,
                AuthorUserId = comment.AuthorUserId,
            });

            return this.RedirectToAction("Details", "TodoTask", new { todoListId, taskId });
        }

        /// <summary>
        /// Deletes a specific comment from a to-do task.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int todoListId, int taskId, int commentId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var comment = await this.GetCommentAsync(todoListId, taskId, commentId);

            if (comment is null)
            {
                return this.NotFound();
            }

            if (!this.IsCommentAuthor(comment) && !await this.CanManageListAsync(todoListId))
            {
                return this.Forbid();
            }

            await this.commentService.DeleteCommentAsync(todoListId, taskId, commentId);

            return this.RedirectToAction("Details", "TodoTask", new { todoListId, taskId });
        }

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

        private async Task<Comment?> GetCommentAsync(int todoListId, int taskId, int commentId)
        {
            var comments = await this.commentService.GetCommentsAsync(todoListId, taskId);

            return comments.FirstOrDefault(item => item.Id == commentId);
        }

        private bool IsCommentAuthor(Comment comment)
        {
            return comment.AuthorUserId == this.CurrentUserId;
        }

        private async Task<bool> CanManageTasksAsync(int todoListId)
        {
            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            return accessRights.CanManageTasks;
        }

        private async Task<bool> CanManageListAsync(int todoListId)
        {
            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            return accessRights.CanManageList;
        }
    }
}
