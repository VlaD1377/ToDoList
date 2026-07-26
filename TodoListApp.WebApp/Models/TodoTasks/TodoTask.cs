namespace TodoListApp.WebApp.Models.TodoTasks
{
    /// <summary>
    /// Represents a to-do task in the web application.
    /// </summary>
    public class TodoTask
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
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the task description.
        /// </summary>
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
        /// Gets or sets the assigned user identifier.
        /// </summary>
        public string AssigneeUserId { get; set; } = string.Empty;
    }
}
