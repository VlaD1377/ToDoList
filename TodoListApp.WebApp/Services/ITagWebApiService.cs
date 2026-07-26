using TodoListApp.WebApp.Models.Tags;
using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides methods for working with tags through the Web API.
    /// </summary>
    public interface ITagWebApiService
    {
        /// <summary>
        /// Gets all tags associated with a specific to-do task.
        /// </summary>
        Task<IReadOnlyCollection<Tag>> GetTaskTagsAsync(int todoListId, int taskId);

        /// <summary>
        /// Gets paginated tags available in the system.
        /// </summary>
        Task<IReadOnlyCollection<Tag>> GetTagsAsync(int pageNumber = 1, int pageSize = 10);

        /// <summary>
        /// Gets paginated to-do tasks associated with a specific tag.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> GetTasksByTagAsync(int tagId, string userId, int pageNumber = 1, int pageSize = 10);

        /// <summary>
        /// Adds a tag to a specific to-do task.
        /// </summary>
        Task AddTagToTaskAsync(int todoListId, int taskId, Tag tag);

        /// <summary>
        /// Removes a tag from a specific to-do task.
        /// </summary>
        Task RemoveTagFromTaskAsync(int todoListId, int taskId, int tagId);
    }
}
