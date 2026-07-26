using TodoListApp.WebApp.Models.TodoLists;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides methods for working with the To-do List Web API.
    /// </summary>
    public interface ITodoListWebApiService
    {
        /// <summary>
        /// Gets a page of to-do lists.
        /// </summary>
        Task<IReadOnlyCollection<TodoList>> GetTodoListsAsync(string userId, int pageNumber = 1, int pageSize = 10);

        /// <summary>
        /// Gets a to-do list by identifier.
        /// </summary>
        Task<TodoList?> GetTodoListAsync(int id);

        /// <summary>
        /// Creates a new to-do list.
        /// </summary>
        Task CreateTodoListAsync(TodoList todoList);

        /// <summary>
        /// Updates an existing to-do list.
        /// </summary>
        Task UpdateTodoListAsync(int id, TodoList todoList);

        /// <summary>
        /// Deletes an existing to-do list.
        /// </summary>
        Task DeleteTodoListAsync(int id);
    }
}
