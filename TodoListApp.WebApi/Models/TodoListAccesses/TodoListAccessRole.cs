namespace TodoListApp.WebApi.Models.TodoListAccesses
{
    /// <summary>
    /// Represents a user's access role for a to-do list.
    /// </summary>
    public enum TodoListAccessRole
    {
        /// <summary>
        /// The user can only view the to-do list and related tasks.
        /// </summary>
        Viewer = 0,

        /// <summary>
        /// The user can view and manage tasks in the to-do list.
        /// </summary>
        Editor = 1,
    }
}
