namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a many-to-many relation between a task and a tag.
    /// </summary>
    public class TaskTagEntity
    {
        /// <summary>
        /// Gets or sets the task identifier.
        /// </summary>
        public int TodoTaskId { get; set; }

        /// <summary>
        /// Gets or sets the related task.
        /// </summary>
        public TodoTaskEntity TodoTask { get; set; } = null!;

        /// <summary>
        /// Gets or sets the tag identifier.
        /// </summary>
        public int TagId { get; set; }

        /// <summary>
        /// Gets or sets the related tag.
        /// </summary>
        public TagEntity Tag { get; set; } = null!;
    }
}
