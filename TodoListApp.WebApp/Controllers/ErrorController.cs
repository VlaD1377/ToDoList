using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides error pages.
    /// </summary>
    [Route("Error")]
    public class ErrorController : Controller
    {
        /// <summary>
        /// Shows an error page for the specified HTTP status code.
        /// </summary>
        [HttpGet("{statusCode:int}")]
        public IActionResult StatusCodePage(int statusCode)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            return this.View("StatusCode", statusCode);
        }

        /// <summary>
        /// Shows the generic error page for unhandled exceptions.
        /// </summary>
        [HttpGet]
        public IActionResult Error()
        {
            var exceptionFeature = this.HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            this.ViewBag.ErrorMessage = exceptionFeature?.Error.Message;

            return this.View();
        }
    }
}
