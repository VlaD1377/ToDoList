namespace TodoListApp.WebApi.Models.TodoListAccesses
{
    /// <summary>
    /// Represents a user's access to a to-do list.
    /// </summary>
    public class TodoListAccess
    {
        /// <summary>
        /// Gets or sets the to-do list identifier.
        /// </summary>
        public int TodoListId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the access role.
        /// </summary>
        public TodoListAccessRole Role { get; set; }
    }
}
