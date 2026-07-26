using TodoListApp.WebApp.Models.TodoListAccesses;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides methods for managing to-do list access through the Web API.
    /// </summary>
    public interface ITodoListAccessWebApiService
    {
        /// <summary>
        /// Gets all access permissions associated with a specific to-do list from the Web API.
        /// </summary>
        Task<IReadOnlyCollection<TodoListAccess>> GetAccessesAsync(int todoListId);

        /// <summary>
        /// Sends a request to grant a user access to a specific to-do list.
        /// </summary>
        Task GrantAccessAsync(int todoListId, TodoListAccess access);

        /// <summary>
        /// Sends a request to update existing access permissions for a to-do list.
        /// </summary>
        Task UpdateAccessAsync(int todoListId, string userId, TodoListAccess access);

        /// <summary>
        /// Sends a request to revoke a user's access to a specific to-do list.
        /// </summary>
        Task RevokeAccessAsync(int todoListId, string userId);

        /// <summary>
        /// Gets the specific access rights of a user for a to-do list.
        /// </summary>
        Task<TodoListAccessRights> GetAccessRightsAsync(int todoListId, string userId);
    }
}
