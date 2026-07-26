using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides common functionality for authorized MVC controllers.
    /// </summary>
    public abstract class AuthorizedController : Controller
    {
        /// <summary>
        /// Gets the current authenticated user identifier.
        /// </summary>
        protected string CurrentUserId =>
            this.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Authenticated user identifier was not found.");
    }
}
