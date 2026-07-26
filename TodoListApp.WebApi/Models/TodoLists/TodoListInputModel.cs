using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.TodoLists
{
    /// <summary>
    /// Represents a to-do list API input model.
    /// </summary>
    public class TodoListInputModel
    {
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
    }
}
