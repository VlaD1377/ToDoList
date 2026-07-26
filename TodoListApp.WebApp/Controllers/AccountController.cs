using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.Account;
using TodoListApp.WebApp.Models.Users;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Manages user account operations including registration, authentication, and password recovery.
    /// </summary>
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        /// <summary>
        /// Displays the user registration view.
        /// </summary>
        [HttpGet]
        public IActionResult Register()
        {
            return this.View();
        }

        /// <summary>
        /// Processes the user registration request.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Register(RegisterModel model)
        {
            if (model is null)
            {
                return Task.FromResult<IActionResult>(this.BadRequest());
            }

            if (!this.ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(this.View(model));
            }

            return this.RegisterCoreAsync(model);
        }

        /// <summary>
        /// Displays the user login view.
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            return this.View();
        }

        /// <summary>
        /// Processes the user login request.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Login(LoginModel model)
        {
            if (model is null)
            {
                return Task.FromResult<IActionResult>(this.BadRequest());
            }

            if (!this.ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(this.View(model));
            }

            return this.LoginCoreAsync(model);
        }

        /// <summary>
        /// Logs out the currently authenticated user.
        /// </summary>
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await this.signInManager.SignOutAsync();
            return this.RedirectToAction("Login", "Account");
        }

        /// <summary>
        /// Displays the forgot password request view.
        /// </summary>
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return this.View();
        }

        /// <summary>
        /// Processes the password recovery request and generates a reset token if the user exists.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> ForgotPassword(ForgotPasswordModel model)
        {
            if (model is null)
            {
                return Task.FromResult<IActionResult>(this.BadRequest());
            }

            if (!this.ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(this.View(model));
            }

            return this.ForgotPasswordCoreAsync(model);
        }

        private async Task<IActionResult> RegisterCoreAsync(RegisterModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
            };

            var result = await this.userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await this.signInManager.SignInAsync(user, isPersistent: false);
                return this.RedirectToAction("Index", "TodoList");
            }

            foreach (var error in result.Errors)
            {
                this.ModelState.AddModelError(string.Empty, error.Description);
            }

            return this.View(model);
        }

        private async Task<IActionResult> LoginCoreAsync(LoginModel model)
        {
            var result = await this.signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return this.RedirectToAction("Index", "TodoList");
            }

            this.ModelState.AddModelError(string.Empty, "Invalid login attempt.");

            return this.View(model);
        }

        private async Task<IActionResult> ForgotPasswordCoreAsync(ForgotPasswordModel model)
        {
            var user = await this.userManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                return this.View("ForgotPasswordConfirmation");
            }

            var token = await this.userManager.GeneratePasswordResetTokenAsync(user);
            _ = token;

            return this.View("ForgotPasswordConfirmation");
        }
    }
}
