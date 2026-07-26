using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models.Account
{
    /// <summary>
    /// Represents the data model for a password recovery request.
    /// </summary>
    public class ForgotPasswordModel
    {
        /// <summary>
        /// Gets or sets the email address associated with the account.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
