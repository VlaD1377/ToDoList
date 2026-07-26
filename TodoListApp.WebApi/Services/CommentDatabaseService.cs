using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.Models.Comments;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides database operations for task comments.
    /// </summary>
    public class CommentDatabaseService : ICommentDatabaseService
    {
        private const string DefaultAuthorUserId = "default-user";

        private readonly TodoListDbContext context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentDatabaseService"/> class.
        /// </summary>
        public CommentDatabaseService(TodoListDbContext context)
        {
            this.context = context;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Comment>> GetCommentsAsync(int todoListId, int taskId)
        {
            return await this.context.Comments
                .AsNoTracking()
                .Where(comment =>
                    comment.TodoTaskId == taskId &&
                    comment.TodoTask.TodoListId == todoListId)
                .OrderBy(comment => comment.CreatedAt)
                .Select(comment => new Comment
                {
                    Id = comment.Id,
                    TodoTaskId = comment.TodoTaskId,
                    Text = comment.Text,
                    CreatedAt = comment.CreatedAt,
                    AuthorUserId = comment.AuthorUserId,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public Task<Comment> AddCommentAsync(int todoListId, int taskId, Comment comment)
        {
            ArgumentNullException.ThrowIfNull(comment);

            return this.AddCommentCoreAsync(todoListId, taskId, comment);
        }

        /// <inheritdoc/>
        public Task<bool> UpdateCommentAsync(int todoListId, int taskId, int commentId, Comment comment)
        {
            ArgumentNullException.ThrowIfNull(comment);

            return this.UpdateCommentCoreAsync(todoListId, taskId, commentId, comment);
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteCommentAsync(int todoListId, int taskId, int commentId)
        {
            var entity = await this.context.Comments.FirstOrDefaultAsync(item =>
                item.Id == commentId &&
                item.TodoTaskId == taskId &&
                item.TodoTask.TodoListId == todoListId);

            if (entity is null)
            {
                return false;
            }

            _ = this.context.Comments.Remove(entity);
            _ = await this.context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Maps a <see cref="CommentEntity"/> object to a <see cref="Comment"/> model.
        /// </summary>
        private static Comment ToModel(CommentEntity entity)
        {
            return new Comment
            {
                Id = entity.Id,
                TodoTaskId = entity.TodoTaskId,
                Text = entity.Text,
                CreatedAt = entity.CreatedAt,
                AuthorUserId = entity.AuthorUserId,
            };
        }

        private async Task<Comment> AddCommentCoreAsync(int todoListId, int taskId, Comment comment)
        {
            var taskExists = await this.context.TodoTasks.AnyAsync(task => task.Id == taskId && task.TodoListId == todoListId);

            if (!taskExists)
            {
                throw new InvalidOperationException("Specified task does not exist.");
            }

            var entity = new CommentEntity
            {
                TodoTaskId = taskId,
                Text = comment.Text,
                CreatedAt = DateTime.UtcNow,
                AuthorUserId = string.IsNullOrWhiteSpace(comment.AuthorUserId) ? DefaultAuthorUserId : comment.AuthorUserId,
            };

            _ = this.context.Comments.Add(entity);
            _ = await this.context.SaveChangesAsync();

            return ToModel(entity);
        }

        private async Task<bool> UpdateCommentCoreAsync(int todoListId, int taskId, int commentId, Comment comment)
        {
            var entity = await this.context.Comments.FirstOrDefaultAsync(item =>
                item.Id == commentId &&
                item.TodoTaskId == taskId &&
                item.TodoTask.TodoListId == todoListId);

            if (entity is null)
            {
                return false;
            }

            entity.Text = comment.Text;

            _ = await this.context.SaveChangesAsync();

            return true;
        }
    }
}
