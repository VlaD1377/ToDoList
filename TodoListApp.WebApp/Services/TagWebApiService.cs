using TodoListApp.WebApp.Models.Tags;
using TodoListApp.WebApp.Models.TodoTasks;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides access to tag endpoints of the Web API.
    /// </summary>
    public class TagWebApiService : ITagWebApiService
    {
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="TagWebApiService"/> class.
        /// </summary>
        public TagWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Tag>> GetTaskTagsAsync(int todoListId, int taskId)
        {
            var requestUri = new Uri($"api/todolists/{todoListId}/tasks/{taskId}/tags", UriKind.Relative);

            var models = await this.httpClient.GetFromJsonAsync<List<TagWebApiModel>>(requestUri);

            return models?.Select(ToTag).ToList() ?? new List<Tag>();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Tag>> GetTagsAsync(int pageNumber = 1, int pageSize = 10)
        {
            var requestUri = new Uri($"api/tags?pageNumber={pageNumber}&pageSize={pageSize}", UriKind.Relative);

            var models = await this.httpClient.GetFromJsonAsync<List<TagWebApiModel>>(requestUri);

            return models?.Select(ToTag).ToList() ?? new List<Tag>();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> GetTasksByTagAsync(int tagId, string userId, int pageNumber = 1, int pageSize = 10)
        {
            var requestUri = new Uri($"api/tags/{tagId}/tasks?userId={Uri.EscapeDataString(userId)}&pageNumber={pageNumber}&pageSize={pageSize}", UriKind.Relative);

            var models = await this.httpClient.GetFromJsonAsync<List<TodoTaskWebApiModel>>(requestUri);

            return models?.Select(ToTodoTask).ToList() ?? new List<TodoTask>();
        }

        /// <inheritdoc/>
        public Task AddTagToTaskAsync(int todoListId, int taskId, Tag tag)
        {
            ArgumentNullException.ThrowIfNull(tag);

            return this.AddTagToTaskCoreAsync(todoListId, taskId, tag);
        }

        /// <inheritdoc/>
        public async Task RemoveTagFromTaskAsync(int todoListId, int taskId, int tagId)
        {
            var requestUri = new Uri($"api/todolists/{todoListId}/tasks/{taskId}/tags/{tagId}", UriKind.Relative);

            var response = await this.httpClient.DeleteAsync(requestUri);

            _ = response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Maps a <see cref="TagWebApiModel"/> to a <see cref="Tag"/> class.
        /// </summary>
        private static Tag ToTag(TagWebApiModel model)
        {
            return new Tag
            {
                Id = model.Id,
                Name = model.Name,
            };
        }

        /// <summary>
        /// Maps a <see cref="Tag"/> to a <see cref="TagInputWebApiModel"/> class.
        /// </summary>
        private static TagInputWebApiModel ToInputWebApiModel(Tag tag)
        {
            return new TagInputWebApiModel
            {
                Name = tag.Name,
            };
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

        private async Task AddTagToTaskCoreAsync(int todoListId, int taskId, Tag tag)
        {
            var requestUri = new Uri($"api/todolists/{todoListId}/tasks/{taskId}/tags", UriKind.Relative);

            var response = await this.httpClient.PostAsJsonAsync(requestUri, ToInputWebApiModel(tag));

            _ = response.EnsureSuccessStatusCode();
        }
    }
}
