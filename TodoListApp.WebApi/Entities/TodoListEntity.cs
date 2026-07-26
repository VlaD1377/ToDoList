using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a to-do list database entity.
    /// </summary>
    public class TodoListEntity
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
        [Required]
        [MaxLength(500)]
        public string OwnerUserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets the tasks in this to-do list.
        /// </summary>
        public ICollection<TodoTaskEntity> Tasks { get; } = new List<TodoTaskEntity>();

        /// <summary>
        /// Gets the users who have access to this to-do list.
        /// </summary>
        public ICollection<TodoListAccessEntity> Accesses { get; } = new List<TodoListAccessEntity>();
    }
}
