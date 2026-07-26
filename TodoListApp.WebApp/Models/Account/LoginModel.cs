using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Account
{
    /// <summary>
    /// Represents the data model for user login authentication.
    /// </summary>
    public class LoginModel
    {
        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's password.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether to persist the user session after closing the browser.
        /// </summary>
        public bool RememberMe { get; set; }
    }
}
