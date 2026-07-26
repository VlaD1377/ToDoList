using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApi.Models.TodoListAccesses;

namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a user's access to a to-do list.
    /// </summary>
    public class TodoListAccessEntity
    {
        /// <summary>
        /// Gets or sets the to-do list identifier.
        /// </summary>
        public int TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the related to-do list.
        /// </summary>
        public TodoListEntity TodoList { get; set; } = null!;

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
