namespace TodoListApp.WebApi.Models.TodoTasks
{
    /// <summary>
    /// Represents a to-do task data object.
    /// </summary>
    public class TodoTask
    {
        /// <summary>
        /// Gets or sets the to-do task identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the parent to-do list identifier.
        /// </summary>
        public int TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the title of list task belongs to.
        /// </summary>
        public string TodoListTitle { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the to-do task title.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the to-do task description.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the creation date and time of the to-do task.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the due date and time of the to-do task.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Gets or sets the to-do task status.
        /// </summary>
        public TodoTaskStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user assigned to the to-do task.
        /// </summary>
        public string AssigneeUserId { get; set; } = string.Empty;
    }
}
