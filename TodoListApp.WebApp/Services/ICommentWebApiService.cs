using TodoListApp.WebApp.Models.Comments;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides methods for working with comments through the Web API.
    /// </summary>
    public interface ICommentWebApiService
    {
        /// <summary>
        /// Gets all comments associated with a specific to-do task.
        /// </summary>
        Task<IReadOnlyCollection<Comment>> GetCommentsAsync(int todoListId, int taskId);

        /// <summary>
        /// Adds a comment to a specific to-do task.
        /// </summary>
        Task AddCommentAsync(int todoListId, int taskId, Comment comment);

        /// <summary>
        /// Updates an existing comment for a specific to-do task.
        /// </summary>
        Task UpdateCommentAsync(int todoListId, int taskId, int commentId, Comment comment);

        /// <summary>
        /// Deletes a specific comment from a to-do task.
        /// </summary>
        Task DeleteCommentAsync(int todoListId, int taskId, int commentId);
    }
}
