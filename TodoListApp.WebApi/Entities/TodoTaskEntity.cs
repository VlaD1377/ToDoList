using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApi.Models.TodoTasks;

namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a to-do task database entity.
    /// </summary>
    public class TodoTaskEntity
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
        /// Gets or sets the related to-do list.
        /// </summary>
        public TodoListEntity TodoList { get; set; } = null!;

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
        /// Gets or sets the date and time when the task was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the task due date.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Gets or sets the task status.
        /// </summary>
        public TodoTaskStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the assigned user.
        /// </summary>
        [MaxLength(500)]
        public string AssigneeUserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets task-tag relations.
        /// </summary>
        public ICollection<TaskTagEntity> TaskTags { get; } = new List<TaskTagEntity>();

        /// <summary>
        /// Gets the comments.
        /// </summary>
        public ICollection<CommentEntity> Comments { get; } = new List<CommentEntity>();
    }
}
