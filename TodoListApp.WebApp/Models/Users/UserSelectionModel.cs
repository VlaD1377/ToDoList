namespace TodoListApp.WebApp.Models.Users
{
    /// <summary>
    /// Represents a user option for selection lists.
    /// </summary>
    public class UserSelectionModel
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the display name.
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;
    }
}
