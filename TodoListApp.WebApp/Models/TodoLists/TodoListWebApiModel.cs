using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.TodoLists
{
    /// <summary>
    /// Represents a to-do list model used for Web API requests.
    /// </summary>
    public class TodoListWebApiModel
    {
        /// <summary>
        /// Gets or sets the to-do list identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the to-do list title.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the to-do list description.
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who owns this to-do list.
        /// </summary>
        [MaxLength(500)]
        public string OwnerUserId { get; set; } = string.Empty;
    }
}
