using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides access to to-do task endpoints of the Web API.
    /// </summary>
    public class TodoTaskWebApiService : ITodoTaskWebApiService
    {
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskWebApiService"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client.</param>
        public TodoTaskWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> GetTasksAsync(int todoListId, int pageNumber = 1, int pageSize = 10)
        {
            var models = await this.httpClient.GetFromJsonAsync<List<TodoTaskWebApiModel>>(
                $"api/todolists/{todoListId}/tasks?pageNumber={pageNumber}&pageSize={pageSize}");

            return models?.Select(ToTodoTask).ToList() ?? new List<TodoTask>();
        }

        /// <inheritdoc/>
        public async Task<TodoTask?> GetTaskAsync(int todoListId, int taskId)
        {
            var model = await this.httpClient.GetFromJsonAsync<TodoTaskWebApiModel>($"api/todolists/{todoListId}/tasks/{taskId}");

            return model is null ? null : ToTodoTask(model);
        }

        /// <inheritdoc/>
        public Task CreateTaskAsync(int todoListId, TodoTask todoTask)
        {
            ArgumentNullException.ThrowIfNull(todoTask);

            return this.CreateTaskCoreAsync(todoListId, todoTask);
        }

        /// <inheritdoc/>
        public Task UpdateTaskAsync(int todoListId, int taskId, TodoTask todoTask)
        {
            ArgumentNullException.ThrowIfNull(todoTask);

            return this.UpdateTaskCoreAsync(todoListId, taskId, todoTask);
        }

        /// <inheritdoc/>
        public async Task DeleteTaskAsync(int todoListId, int taskId)
        {
            var response = await this.httpClient.DeleteAsync(new Uri($"api/todolists/{todoListId}/tasks/{taskId}", UriKind.Relative));

            _ = response.EnsureSuccessStatusCode();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> GetAssignedTasksAsync(
            string assigneeUserId,
            TodoTaskStatus? status = null,
            string? sortBy = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var query = $"api/tasks/assigned?assigneeUserId={Uri.EscapeDataString(assigneeUserId)}&pageNumber={pageNumber}&pageSize={pageSize}";

            if (status.HasValue)
            {
                query += $"&status={status.Value}";
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                query += $"&sortBy={sortBy}";
            }

            var models = await this.httpClient.GetFromJsonAsync<List<TodoTaskWebApiModel>>(query);

            return models?.Select(ToTodoTask).ToList() ?? new List<TodoTask>();
        }

        /// <inheritdoc/>
        public async Task UpdateTaskStatusAsync(int taskId, TodoTaskStatus status)
        {
            var requestUri = new Uri($"api/tasks/assigned/{taskId}/status?status={status}", UriKind.Relative);

            var response = await this.httpClient.PutAsync(requestUri, content: null);

            _ = response.EnsureSuccessStatusCode();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> SearchTasksAsync(
            string userId,
            string? title = null,
            DateTime? createdDate = null,
            DateTime? dueDate = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var query = $"api/tasks/search?userId={Uri.EscapeDataString(userId)}&pageNumber={pageNumber}&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(title))
            {
                query += $"&title={Uri.EscapeDataString(title)}";
            }

            if (createdDate.HasValue)
            {
                query += $"&createdDate={createdDate.Value:yyyy-MM-dd}";
            }

            if (dueDate.HasValue)
            {
                query += $"&dueDate={dueDate.Value:yyyy-MM-dd}";
            }

            var models = await this.httpClient.GetFromJsonAsync<List<TodoTaskWebApiModel>>(query);

            return models?.Select(ToTodoTask).ToList() ?? new List<TodoTask>();
        }

        /// <summary>
        /// Maps a <see cref="TodoTaskWebApiModel"/> to a <see cref="TodoTask"/> class.
        /// </summary>
        private static TodoTask ToTodoTask(TodoTaskWebApiModel model)
        {
            return new TodoTask
            {
                Id = model.Id,
                TodoListId = model.TodoListId,
                TodoListTitle = model.TodoListTitle,
                Title = model.Title,
                Description = model.Description,
                CreatedAt = model.CreatedAt,
                DueDate = model.DueDate,
                Status = model.Status,
                AssigneeUserId = model.AssigneeUserId ?? string.Empty,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoTask"/> to a <see cref="TodoTaskInputWebApiModel"/> class.
        /// </summary>
        private static TodoTaskInputWebApiModel ToInputWebApiModel(TodoTask todoTask)
        {
            return new TodoTaskInputWebApiModel
            {
                Title = todoTask.Title,
                Description = todoTask.Description,
                DueDate = todoTask.DueDate,
                Status = todoTask.Status,
                AssigneeUserId = todoTask.AssigneeUserId,
            };
        }

        private async Task CreateTaskCoreAsync(int todoListId, TodoTask todoTask)
        {
            var response = await this.httpClient.PostAsJsonAsync($"api/todolists/{todoListId}/tasks", ToInputWebApiModel(todoTask));

            _ = response.EnsureSuccessStatusCode();
        }

        private async Task UpdateTaskCoreAsync(int todoListId, int taskId, TodoTask todoTask)
        {
            var response = await this.httpClient.PutAsJsonAsync($"api/todolists/{todoListId}/tasks/{taskId}", ToInputWebApiModel(todoTask));

            _ = response.EnsureSuccessStatusCode();
        }
    }
}
