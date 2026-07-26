using TodoListApp.WebApp.Models.TodoLists;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides access to the To-do List Web API.
    /// </summary>
    public class TodoListWebApiService : ITodoListWebApiService
    {
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListWebApiService"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client.</param>
        public TodoListWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoList>> GetTodoListsAsync(string userId, int pageNumber = 1, int pageSize = 10)
        {
            var models = await this.httpClient.GetFromJsonAsync<List<TodoListWebApiModel>>(
                    $"api/todolists?userId={Uri.EscapeDataString(userId)}&pageNumber={pageNumber}&pageSize={pageSize}");

            return models?.Select(ToTodoList).ToList() ?? new List<TodoList>();
        }

        /// <inheritdoc/>
        public async Task<TodoList?> GetTodoListAsync(int id)
        {
            var model = await this.httpClient.GetFromJsonAsync<TodoListWebApiModel>($"api/todolists/{id}");

            return model is null ? null : ToTodoList(model);
        }

        /// <inheritdoc/>
        public Task CreateTodoListAsync(TodoList todoList)
        {
            ArgumentNullException.ThrowIfNull(todoList);

            return this.CreateTodoListCoreAsync(todoList);
        }

        /// <inheritdoc/>
        public Task UpdateTodoListAsync(int id, TodoList todoList)
        {
            ArgumentNullException.ThrowIfNull(todoList);

            return this.UpdateTodoListCoreAsync(id, todoList);
        }

        /// <inheritdoc/>
        public async Task DeleteTodoListAsync(int id)
        {
            var response = await this.httpClient.DeleteAsync(new Uri($"api/todolists/{id}", UriKind.Relative));

            _ = response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Maps a <see cref="TodoListWebApiModel"/> to a <see cref="TodoList"/>.
        /// </summary>
        private static TodoList ToTodoList(TodoListWebApiModel model)
        {
            return new TodoList
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                OwnerUserId = model.OwnerUserId,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoList"/> to a <see cref="TodoListInputWebApiModel"/>.
        /// </summary>
        private static TodoListInputWebApiModel ToInputWebApiModel(TodoList todoList)
        {
            return new TodoListInputWebApiModel
            {
                Title = todoList.Title,
                Description = todoList.Description,
            };
        }

        private async Task CreateTodoListCoreAsync(TodoList todoList)
        {
            var response = await this.httpClient.PostAsJsonAsync(
                $"api/todolists?userId={Uri.EscapeDataString(todoList.OwnerUserId)}",
                ToInputWebApiModel(todoList));

            _ = response.EnsureSuccessStatusCode();
        }

        private async Task UpdateTodoListCoreAsync(int id, TodoList todoList)
        {
            var response = await this.httpClient.PutAsJsonAsync($"api/todolists/{id}", ToInputWebApiModel(todoList));

            _ = response.EnsureSuccessStatusCode();
        }
    }
}
