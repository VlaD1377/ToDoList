using TodoListApp.WebApi.Models.Tags;
using TodoListApp.WebApi.Models.TodoTasks;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides operations for managing task tags in the database.
    /// </summary>
    public interface ITagDatabaseService
    {
        /// <summary>
        /// Gets all tags associated with a specific to-do task.
        /// </summary>
        Task<IReadOnlyCollection<Tag>> GetTaskTagsAsync(int todoListId, int taskId);

        /// <summary>
        /// Gets paginated tags available in the system.
        /// </summary>
        Task<IReadOnlyCollection<Tag>> GetTagsAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Gets paginated to-do tasks associated with a specific tag.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> GetTasksByTagAsync(int tagId, string userId, int pageNumber, int pageSize);

        /// <summary>
        /// Adds a new or existing tag to a specific to-do task.
        /// </summary>
        Task<Tag> AddTagToTaskAsync(int todoListId, int taskId, string tagName);

        /// <summary>
        /// Removes a tag from a specific to-do task.
        /// </summary>
        Task<bool> RemoveTagFromTaskAsync(int todoListId, int taskId, int tagId);
    }
}
