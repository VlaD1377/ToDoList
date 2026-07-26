using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Tags
{
    /// <summary>
    /// Represents a tag model used for Web API create requests.
    /// </summary>
    public class TagInputWebApiModel
    {
        /// <summary>
        /// Gets or sets the tag name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
