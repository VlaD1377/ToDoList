using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Tags
{
    /// <summary>
    /// Represents a tag API input model.
    /// </summary>
    public class TagInputModel
    {
        /// <summary>
        /// Gets or sets the tag name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
