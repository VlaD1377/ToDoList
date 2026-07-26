namespace TodoListApp.WebApp.Models.Tags
{
    /// <summary>
    /// Represents a tag data object.
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// Gets or sets the tag identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the tag name.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }
}
