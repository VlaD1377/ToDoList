using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Tags
{
    /// <summary>
    /// Represents a tag view model.
    /// </summary>
    public class TagModel
    {
        /// <summary>
        /// Gets or sets the tag identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the tag name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
