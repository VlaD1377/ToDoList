using TodoListApp.WebApp.Models.Comments;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides access to comment endpoints of the Web API.
    /// </summary>
    public class CommentWebApiService : ICommentWebApiService
    {
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentWebApiService"/> class.
        /// </summary>
        public CommentWebApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Comment>> GetCommentsAsync(int todoListId, int taskId)
        {
            var models = await this.httpClient.GetFromJsonAsync<List<CommentWebApiModel>>(
                $"api/todolists/{todoListId}/tasks/{taskId}/comments");

            return models?.Select(ToComment).ToList() ?? new List<Comment>();
        }

        /// <inheritdoc/>
        public Task AddCommentAsync(int todoListId, int taskId, Comment comment)
        {
            ArgumentNullException.ThrowIfNull(comment);

            return this.AddCommentCoreAsync(todoListId, taskId, comment);
        }

        /// <inheritdoc/>
        public Task UpdateCommentAsync(int todoListId, int taskId, int commentId, Comment comment)
        {
            ArgumentNullException.ThrowIfNull(comment);

            return this.UpdateCommentCoreAsync(todoListId, taskId, commentId, comment);
        }

        /// <inheritdoc/>
        public async Task DeleteCommentAsync(int todoListId, int taskId, int commentId)
        {
            var requestUri = new Uri($"api/todolists/{todoListId}/tasks/{taskId}/comments/{commentId}", UriKind.Relative);

            var response = await this.httpClient.DeleteAsync(requestUri);

            _ = response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Maps a <see cref="CommentWebApiModel"/> to a <see cref="Comment"/> class.
        /// </summary>
        private static Comment ToComment(CommentWebApiModel model)
        {
            return new Comment
            {
                Id = model.Id,
                TodoTaskId = model.TodoTaskId,
                Text = model.Text,
                CreatedAt = model.CreatedAt,
                AuthorUserId = model.AuthorUserId ?? string.Empty,
            };
        }

        /// <summary>
        /// Maps a <see cref="Comment"/> to a <see cref="CommentInputWebApiModel"/> class.
        /// </summary>
        private static CommentInputWebApiModel ToInputWebApiModel(Comment comment)
        {
            return new CommentInputWebApiModel
            {
                Text = comment.Text,
                AuthorUserId = comment.AuthorUserId,
            };
        }

        private async Task AddCommentCoreAsync(int todoListId, int taskId, Comment comment)
        {
            var response = await this.httpClient.PostAsJsonAsync(
                $"api/todolists/{todoListId}/tasks/{taskId}/comments",
                ToInputWebApiModel(comment));

            _ = response.EnsureSuccessStatusCode();
        }

        private async Task UpdateCommentCoreAsync(int todoListId, int taskId, int commentId, Comment comment)
        {
            var response = await this.httpClient.PutAsJsonAsync(
                $"api/todolists/{todoListId}/tasks/{taskId}/comments/{commentId}",
                ToInputWebApiModel(comment));

            _ = response.EnsureSuccessStatusCode();
        }
    }
}
