using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Tags
{
    /// <summary>
    /// Represents a tag model used for Web API requests and responses.
    /// </summary>
    public class TagWebApiModel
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
