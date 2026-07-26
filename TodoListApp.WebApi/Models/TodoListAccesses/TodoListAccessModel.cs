using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.TodoListAccesses
{
    /// <summary>
    /// Represents a to-do list access API model.
    /// </summary>
    public class TodoListAccessModel
    {
        /// <summary>
        /// Gets or sets the to-do list identifier.
        /// </summary>
        public int TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the access role.
        /// </summary>
        public TodoListAccessRole Role { get; set; }
    }
}
