using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Comments
{
    /// <summary>
    /// Represents a comment model used for Web API requests and responses.
    /// </summary>
    public class CommentWebApiModel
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
        [Required]
        [MaxLength(1000)]
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the comment creation date.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created the comment.
        /// </summary>
        [MaxLength(500)]
        public string? AuthorUserId { get; set; }
    }
}
