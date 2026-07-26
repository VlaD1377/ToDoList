using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.TodoListAccesses
{
    /// <summary>
    /// Represents a to-do list access model used for Web API create and update requests.
    /// </summary>
    public class TodoListAccessInputWebApiModel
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
        public TodoListAccessRole Role { get; set; }
    }
}
