namespace TodoListApp.WebApp.Models.Comments
{
    /// <summary>
    /// Represents a comment data object.
    /// </summary>
    public class Comment
    {
        /// <summary>
        /// Gets or sets the comment identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the task identifier.
        /// </summary>
        public int TodoTaskId { get; set; }

        /// <summary>
        /// Gets or sets the comment text.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the comment creation date.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created the comment.
        /// </summary>
        public string AuthorUserId { get; set; } = string.Empty;
    }
}
