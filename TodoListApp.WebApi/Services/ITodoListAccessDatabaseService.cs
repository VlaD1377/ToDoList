using TodoListApp.WebApi.Models.TodoListAccesses;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides operations for managing access to to-do lists.
    /// </summary>
    public interface ITodoListAccessDatabaseService
    {
        /// <summary>
        /// Gets all access permissions associated with a specific to-do list.
        /// </summary>
        Task<IReadOnlyCollection<TodoListAccess>> GetAccessesAsync(int todoListId);

        /// <summary>
        /// Grants a user access to a specific to-do list.
        /// </summary>
        Task<TodoListAccess> GrantAccessAsync(TodoListAccess access);

        /// <summary>
        /// Updates existing access permissions for a to-do list.
        /// </summary>
        Task<bool> UpdateAccessAsync(TodoListAccess access);

        /// <summary>
        /// Revokes a user's access to a specific to-do list.
        /// </summary>
        Task<bool> RevokeAccessAsync(int todoListId, string userId);

        /// <summary>
        /// Gets the specific access rights of a user for a to-do list.
        /// </summary>
        Task<TodoListAccessRights> GetAccessRightsAsync(int todoListId, string userId);
    }
}
