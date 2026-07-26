using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides methods for working with to-do tasks through the Web API.
    /// </summary>
    public interface ITodoTaskWebApiService
    {
        /// <summary>
        /// Gets a page of to-do tasks.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> GetTasksAsync(int todoListId, int pageNumber = 1, int pageSize = 10);

        /// <summary>
        /// Gets a to-do task by identifier.
        /// </summary>
        Task<TodoTask?> GetTaskAsync(int todoListId, int taskId);

        /// <summary>
        /// Creates a new to-do task.
        /// </summary>
        Task CreateTaskAsync(int todoListId, TodoTask todoTask);

        /// <summary>
        /// Updates an existing to-do task.
        /// </summary>
        Task UpdateTaskAsync(int todoListId, int taskId, TodoTask todoTask);

        /// <summary>
        /// Deletes an existing to-do task.
        /// </summary>
        Task DeleteTaskAsync(int todoListId, int taskId);

        /// <summary>
        /// Gets a page of tasks assigned to the current user, filtered and sorted.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> GetAssignedTasksAsync(
            string assigneeUserId,
            TodoTaskStatus? status = null,
            string? sortBy = null,
            int pageNumber = 1,
            int pageSize = 10);

        /// <summary>
        /// Updates the status of an existing task.
        /// </summary>
        Task UpdateTaskStatusAsync(int taskId, TodoTaskStatus status);

        /// <summary>
        /// Searches for to-do tasks based on title, creation date, and due date with pagination.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> SearchTasksAsync(
            string userId,
            string? title = null,
            DateTime? createdDate = null,
            DateTime? dueDate = null,
            int pageNumber = 1,
            int pageSize = 10);
    }
}
