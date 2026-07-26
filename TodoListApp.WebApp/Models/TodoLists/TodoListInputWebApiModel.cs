using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.TodoLists
{
    /// <summary>
    /// Represents a to-do list model used for Web API create and update requests.
    /// </summary>
    public class TodoListInputWebApiModel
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
