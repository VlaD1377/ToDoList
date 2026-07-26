using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models.TodoListAccesses;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers
{
    /// <summary>
    /// Provides REST API endpoints for managing access to to-do lists.
    /// </summary>
    [ApiController]
    [Route("api/todolists/{todoListId:int}/accesses")]
    [Authorize]
    public class TodoListAccessController : ControllerBase
    {
        private readonly ITodoListAccessDatabaseService accessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListAccessController"/> class.
        /// </summary>
        public TodoListAccessController(ITodoListAccessDatabaseService accessService)
        {
            this.accessService = accessService;
        }

        /// <summary>
        /// Gets all access permissions associated with a specific to-do list.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<TodoListAccessModel>>> GetAccessesAsync(int todoListId)
        {
            var accesses = await this.accessService.GetAccessesAsync(todoListId);

            return this.Ok(accesses.Select(ToModel));
        }

        /// <summary>
        /// Grants a user access to a specific to-do list.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TodoListAccessModel>> GrantAccessAsync(int todoListId, TodoListAccessInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var access = await this.accessService.GrantAccessAsync(ToAccess(todoListId, model));

            return this.Created(
                new Uri($"api/todolists/{todoListId}/accesses/{access.UserId}", UriKind.Relative),
                ToModel(access));
        }

        /// <summary>
        /// Updates existing access permissions for a to-do list.
        /// </summary>
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateAccessAsync(int todoListId, string userId, TodoListAccessInputModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            var updated = await this.accessService.UpdateAccessAsync(ToAccess(todoListId, userId, model));

            return updated ? this.NoContent() : this.NotFound();
        }

        /// <summary>
        /// Revokes a user's access to a specific to-do list.
        /// </summary>
        [HttpDelete("{userId}")]
        public async Task<IActionResult> RevokeAccessAsync(int todoListId, string userId)
        {
            var revoked = await this.accessService.RevokeAccessAsync(todoListId, userId);

            return revoked ? this.NoContent() : this.NotFound();
        }

        /// <summary>
        /// Gets access rights for a user on a specific to-do list.
        /// </summary>
        [HttpGet("{userId}/rights")]
        public async Task<ActionResult<TodoListAccessRightsModel>> GetAccessRightsAsync(int todoListId, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return this.BadRequest("User identifier is required.");
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(todoListId, userId);

            return this.Ok(ToModel(accessRights));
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
        /// Maps a <see cref="TodoListAccessRights"/> to a <see cref="TodoListAccessRightsModel"/> class.
        /// </summary>
        private static TodoListAccessRightsModel ToModel(TodoListAccessRights accessRights)
        {
            return new TodoListAccessRightsModel
            {
                IsOwner = accessRights.IsOwner,
                IsEditor = accessRights.IsEditor,
                IsViewer = accessRights.IsViewer,
                CanView = accessRights.CanView,
                CanManageList = accessRights.CanManageList,
                CanManageAccess = accessRights.CanManageAccess,
                CanManageTasks = accessRights.CanManageTasks,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccessInputModel"/> to a <see cref="TodoListAccess"/> class.
        /// </summary>
        private static TodoListAccess ToAccess(int todoListId, TodoListAccessInputModel model)
        {
            return new TodoListAccess
            {
                TodoListId = todoListId,
                UserId = model.UserId,
                Role = model.Role ?? TodoListAccessRole.Viewer,
            };
        }

        /// <summary>
        /// Maps a <see cref="TodoListAccessInputModel"/> to a <see cref="TodoListAccess"/> class.
        /// </summary>
        private static TodoListAccess ToAccess(int todoListId, string userId, TodoListAccessInputModel model)
        {
            return new TodoListAccess
            {
                TodoListId = todoListId,
                UserId = userId,
                Role = model.Role ?? TodoListAccessRole.Viewer,
            };
        }
    }
}
