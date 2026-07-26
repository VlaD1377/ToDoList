using TodoListApp.WebApi.Models.TodoLists;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides operations for managing to-do lists in the database.
    /// </summary>
    public interface ITodoListDatabaseService
    {
        /// <summary>
        /// Gets paginated to-do lists.
        /// </summary>
        Task<IReadOnlyCollection<TodoList>> GetTodoListsAsync(string userId, int pageNumber, int pageSize);

        /// <summary>
        /// Gets a to-do list by identifier.
        /// </summary>
        Task<TodoList?> GetTodoListAsync(int id);

        /// <summary>
        /// Creates a new to-do list.
        /// </summary>
        Task<TodoList> CreateTodoListAsync(TodoList todoList);

        /// <summary>
        /// Updates an existing to-do list.
        /// </summary>
        Task<bool> UpdateTodoListAsync(int id, TodoList todoList);

        /// <summary>
        /// Deletes an existing to-do list.
        /// </summary>
        Task<bool> DeleteTodoListAsync(int id);
    }
}
