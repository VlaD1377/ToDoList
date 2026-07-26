using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.TodoListAccesses
{
    /// <summary>
    /// Represents a to-do list access API input model.
    /// </summary>
    public class TodoListAccessInputModel
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the access role.
        /// </summary>
        [Required]
        public TodoListAccessRole? Role { get; set; }
    }
}
