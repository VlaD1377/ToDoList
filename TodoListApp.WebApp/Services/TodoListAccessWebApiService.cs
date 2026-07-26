using TodoListApp.WebApp.Models.TodoListAccesses;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides access to to-do list access endpoints of the Web API.
    /// </summary>
    public class TodoListAccessWebApiService : ITodoListAccessWebApiService
    {
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListAccessWebApiService"/> class.
        /// </summary>
        public TodoListAccessWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoListAccess>> GetAccessesAsync(int todoListId)
        {
            var models = await this.httpClient.GetFromJsonAsync<List<TodoListAccessWebApiModel>>($"api/todolists/{todoListId}/accesses");

            return models?.Select(ToAccess).ToList() ?? new List<TodoListAccess>();
        }

        /// <inheritdoc/>
        public Task GrantAccessAsync(int todoListId, TodoListAccess access)
        {
            ArgumentNullException.ThrowIfNull(access);

            return this.GrantAccessCoreAsync(todoListId, access);
        }

        /// <inheritdoc/>
        public Task UpdateAccessAsync(int todoListId, string userId, TodoListAccess access)
        {
            ArgumentNullException.ThrowIfNull(access);

            return this.UpdateAccessCoreAsync(todoListId, userId, access);
        }

        /// <inheritdoc/>
        public async Task RevokeAccessAsync(int todoListId, string userId)
        {
            var requestUri = new Uri($"api/todolists/{todoListId}/accesses/{Uri.EscapeDataString(userId)}", UriKind.Relative);

            var response = await this.httpClient.DeleteAsync(requestUri);

            _ = response.EnsureSuccessStatusCode();
        }

        /// <inheritdoc/>
        public async Task<TodoListAccessRights> GetAccessRightsAsync(int todoListId, string userId)
        {
            var model = await this.httpClient.GetFromJsonAsync<TodoListAccessRightsWebApiModel>(
                $"api/todolists/{todoListId}/accesses/{Uri.EscapeDataString(userId)}/rights");

            return model is null ? new TodoListAccessRights() : ToAccessRights(model);
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccessWebApiModel"/> to a <see cref="TodoListAccess"/> class.
        /// </summary>
        private static TodoListAccess ToAccess(TodoListAccessWebApiModel model)
        {
            return new TodoListAccess
            {
                TodoListId = model.TodoListId,
                UserId = model.UserId,
                Role = model.Role,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccess"/> to a <see cref="TodoListAccessInputWebApiModel"/> class.
        /// </summary>
        private static TodoListAccessInputWebApiModel ToInputWebApiModel(TodoListAccess access)
        {
            return new TodoListAccessInputWebApiModel
            {
                UserId = access.UserId,
                Role = access.Role,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccessRightsWebApiModel"/> to a <see cref="TodoListAccessRights"/> class.
        /// </summary>
        private static TodoListAccessRights ToAccessRights(TodoListAccessRightsWebApiModel model)
        {
            return new TodoListAccessRights
            {
                IsOwner = model.IsOwner,
                IsEditor = model.IsEditor,
                IsViewer = model.IsViewer,
            };
        }

        private async Task GrantAccessCoreAsync(int todoListId, TodoListAccess access)
        {
            var response = await this.httpClient.PostAsJsonAsync($"api/todolists/{todoListId}/accesses", ToInputWebApiModel(access));

            _ = response.EnsureSuccessStatusCode();
        }

        private async Task UpdateAccessCoreAsync(int todoListId, string userId, TodoListAccess access)
        {
            var response = await this.httpClient.PutAsJsonAsync(
                $"api/todolists/{todoListId}/accesses/{Uri.EscapeDataString(userId)}",
                ToInputWebApiModel(access));

            _ = response.EnsureSuccessStatusCode();
        }
    }
}
