using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.TodoListAccesses;
using TodoListApp.WebApp.Models.Users;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for managing to-do list access.
    /// </summary>
    [Authorize]
    public class TodoListAccessController : AuthorizedController
    {
        private readonly ITodoListAccessWebApiService accessService;
        private readonly IUserDisplayNameService userDisplayNameService;
        private readonly UserManager<ApplicationUser> userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListAccessController"/> class.
        /// </summary>
        public TodoListAccessController(
            ITodoListAccessWebApiService accessService,
            IUserDisplayNameService userDisplayNameService,
            UserManager<ApplicationUser> userManager)
        {
            this.accessService = accessService;
            this.userDisplayNameService = userDisplayNameService;
            this.userManager = userManager;
        }

        /// <summary>
        /// Displays the list of access permissions for a specific to-do list.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(int todoListId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            if (!await this.CanManageAccessAsync(todoListId))
            {
                return this.Forbid();
            }

            var accesses = await this.accessService.GetAccessesAsync(todoListId);

            var sharedUserIds = accesses
                .Select(access => access.UserId)
                .ToHashSet(StringComparer.Ordinal);

            this.ViewBag.TodoListId = todoListId;
            this.ViewBag.Users = this.GetAvailableUserSelectionModels(sharedUserIds);

            var models = accesses.Select(ToModel).ToList();

            this.ViewBag.UserDisplayNames = this.userDisplayNameService.GetDisplayNames(
                accesses.Select(access => access.UserId),
                this.CurrentUserId);

            return this.View(models);
        }

        /// <summary>
        /// Grants a user access to a specific to-do list.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Grant(TodoListAccessModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            if (!this.ModelState.IsValid)
            {
                return this.RedirectToAction(nameof(this.Index), new { todoListId = model.TodoListId });
            }

            if (!await this.CanManageAccessAsync(model.TodoListId))
            {
                return this.Forbid();
            }

            await this.accessService.GrantAccessAsync(model.TodoListId, ToAccess(model));

            return this.RedirectToAction(nameof(this.Index), new { todoListId = model.TodoListId });
        }

        /// <summary>
        /// Updates existing access permissions for a to-do list.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(TodoListAccessModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            if (!this.ModelState.IsValid)
            {
                return this.RedirectToAction(nameof(this.Index), new { todoListId = model.TodoListId });
            }

            if (!await this.CanManageAccessAsync(model.TodoListId))
            {
                return this.Forbid();
            }

            await this.accessService.UpdateAccessAsync(model.TodoListId, model.UserId, ToAccess(model));

            return this.RedirectToAction(nameof(this.Index), new { todoListId = model.TodoListId });
        }

        /// <summary>
        /// Revokes a user's access to a specific to-do list.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Revoke(int todoListId, string userId)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            if (!await this.CanManageAccessAsync(todoListId))
            {
                return this.Forbid();
            }

            await this.accessService.RevokeAccessAsync(todoListId, userId);

            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccess"/> to a <see cref="TodoListAccessModel"/> class.
        /// </summary>
        private static TodoListAccessModel ToModel(TodoListAccess access)
        {
            return new TodoListAccessModel
            {
                TodoListId = access.TodoListId,
                UserId = access.UserId,
                Role = access.Role,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccessModel"/> to a <see cref="TodoListAccess"/> class.
        /// </summary>
        private static TodoListAccess ToAccess(TodoListAccessModel model)
        {
            return new TodoListAccess
            {
                TodoListId = model.TodoListId,
                UserId = model.UserId,
                Role = model.Role,
            };
        }

        /// <summary>
        /// Gets a list of users formatted for a selection dropdown or list.
        /// </summary>
        private List<UserSelectionModel> GetAvailableUserSelectionModels(HashSet<string> excludedUserIds)
        {
            return this.userManager.Users
                .Where(user =>
                    user.Id != this.CurrentUserId &&
                    !excludedUserIds.Contains(user.Id))
                .OrderBy(user => user.Email)
                .Select(user => new UserSelectionModel
                {
                    Id = user.Id,
                    DisplayName = user.Email ?? user.UserName ?? user.Id,
                })
                .ToList();
        }

        private async Task<bool> CanManageAccessAsync(int todoListId)
        {
            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, this.CurrentUserId);

            return accessRights.CanManageAccess;
        }
    }
}
