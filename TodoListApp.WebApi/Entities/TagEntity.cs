using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a tag database entity.
    /// </summary>
    public class TagEntity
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

        /// <summary>
        /// Gets task-tag relations.
        /// </summary>
        public ICollection<TaskTagEntity> TaskTags { get; } = new List<TaskTagEntity>();
    }
}
