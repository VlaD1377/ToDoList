using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.TodoTasks
{
    /// <summary>
    /// Represents a to-do task model used for Web API requests.
    /// </summary>
    public class TodoTaskWebApiModel
    {
        /// <summary>
        /// Gets or sets the task identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the to-do list identifier.
        /// </summary>
        public int TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the title of list task belongs to.
        /// </summary>
        public string TodoListTitle { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the task title.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the task description.
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the task creation date.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the task due date.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Gets or sets the task status.
        /// </summary>
        public TodoTaskStatus Status { get; set; } = TodoTaskStatus.NotStarted;

        /// <summary>
        /// Gets or sets the assigned user identifier.
        /// </summary>
        [MaxLength(500)]
        public string? AssigneeUserId { get; set; }
    }
}
