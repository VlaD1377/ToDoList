using TodoListApp.WebApi.Models.Comments;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides operations for managing task comments in the database.
    /// </summary>
    public interface ICommentDatabaseService
    {
        /// <summary>
        /// Gets all comments associated with a specific to-do task.
        /// </summary>
        Task<IReadOnlyCollection<Comment>> GetCommentsAsync(int todoListId, int taskId);

        /// <summary>
        /// Adds a new comment to a specific to-do task.
        /// </summary>
        Task<Comment> AddCommentAsync(int todoListId, int taskId, Comment comment);

        /// <summary>
        /// Updates an existing comment on a specific to-do task.
        /// </summary>
        Task<bool> UpdateCommentAsync(int todoListId, int taskId, int commentId, Comment comment);

        /// <summary>
        /// Deletes a specific comment from a to-do task.
        /// </summary>
        Task<bool> DeleteCommentAsync(int todoListId, int taskId, int commentId);
    }
}
