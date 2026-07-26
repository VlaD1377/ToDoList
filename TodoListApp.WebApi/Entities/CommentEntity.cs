using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a comment database entity.
    /// </summary>
    public class CommentEntity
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
        /// Gets or sets the related task.
        /// </summary>
        public TodoTaskEntity TodoTask { get; set; } = null!;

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
        [Required]
        [MaxLength(500)]
        public string AuthorUserId { get; set; } = string.Empty;
    }
}
