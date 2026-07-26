using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Comments
{
    /// <summary>
    /// Represents a comment model used for Web API create and update requests.
    /// </summary>
    public class CommentInputWebApiModel
    {
        /// <summary>
        /// Gets or sets the comment text.
        /// </summary>
        [Required]
        [MaxLength(1000)]
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the user who created the comment.
        /// </summary>
        [MaxLength(500)]
        public string? AuthorUserId { get; set; }
    }
}
