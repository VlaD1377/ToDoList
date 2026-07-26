using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Comments
{
    /// <summary>
    /// Represents a comment API input model.
    /// </summary>
    public class CommentInputModel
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
