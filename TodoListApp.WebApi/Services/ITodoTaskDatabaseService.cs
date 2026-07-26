using TodoListApp.WebApi.Models.TodoTasks;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides operations for managing to-do tasks in the database.
    /// </summary>
    public interface ITodoTaskDatabaseService
    {
        /// <summary>
        /// Gets paginated to-do tasks for a specific to-do list.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> GetTasksAsync(int todoListId, int pageNumber, int pageSize);

        /// <summary>
        /// Gets a to-do task by identifiers.
        /// </summary>
        Task<TodoTask?> GetTaskAsync(int todoListId, int taskId);

        /// <summary>
        /// Creates a new to-do task in a specific to-do list.
        /// </summary>
        Task<TodoTask> CreateTaskAsync(int todoListId, TodoTask task);

        /// <summary>
        /// Updates an existing to-do task.
        /// </summary>
        Task<bool> UpdateTaskAsync(int todoListId, int taskId, TodoTask task);

        /// <summary>
        /// Deletes an existing to-do task.
        /// </summary>
        Task<bool> DeleteTaskAsync(int todoListId, int taskId);

        /// <summary>
        /// Gets paginated and filtered tasks assigned to a specific user.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> GetAssignedTasksAsync(
            string assigneeUserId,
            TodoTaskStatus? status,
            string? sortBy,
            int pageNumber,
            int pageSize);

        /// <summary>
        /// Updates the status of an existing task.
        /// </summary>
        Task<bool> UpdateTaskStatusAsync(int taskId, TodoTaskStatus status);

        /// <summary>
        /// Searches for to-do tasks based on title, creation date, and due date with pagination.
        /// </summary>
        Task<IReadOnlyCollection<TodoTask>> SearchTasksAsync(
            string userId,
            string? title,
            DateTime? createdDate,
            DateTime? dueDate,
            int pageNumber,
            int pageSize);
    }
}
