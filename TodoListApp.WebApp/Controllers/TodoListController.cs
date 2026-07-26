using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.TodoLists;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers
{
    /// <summary>
    /// Provides browser UI actions for managing to-do lists.
    /// </summary>
    [Authorize]
    public class TodoListController : AuthorizedController
    {
        private readonly ITodoListWebApiService todoListService;
        private readonly ITodoListAccessWebApiService accessService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListController"/> class.
        /// </summary>
        public TodoListController(ITodoListWebApiService todoListService, ITodoListAccessWebApiService accessService)
        {
            this.todoListService = todoListService;
            this.accessService = accessService;
        }

        /// <summary>
        /// Shows a list of to-do lists.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var todoLists = await this.todoListService.GetTodoListsAsync(this.CurrentUserId);

            var models = new List<TodoListItemModel>();

            foreach (var todoList in todoLists)
            {
                var rights = await this.accessService.GetAccessRightsAsync(todoList.Id, this.CurrentUserId);

                models.Add(new TodoListItemModel
                {
                    TodoList = new TodoListModel
                    {
                        Id = todoList.Id,
                        Title = todoList.Title,
                        Description = todoList.Description,
                        OwnerUserId = todoList.OwnerUserId,
                    },
                    AccessRights = rights,
                });
            }

            return this.View(models);
        }

        /// <summary>
        /// Shows the create page.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            return this.View(new TodoListModel());
        }

        /// <summary>
        /// Creates a new to-do list.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoListModel model)
        {
            if (model is null)
            {
                return this.BadRequest();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.todoListService.CreateTodoListAsync(new TodoList
            {
                Title = model.Title,
                Description = model.Description,
                OwnerUserId = this.CurrentUserId,
            });

            return this.RedirectToAction(nameof(this.Index));
        }

        /// <summary>
        /// Shows the edit page.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(id, this.CurrentUserId);

            if (!accessRights.CanManageList)
            {
                return this.Forbid();
            }

            var todoList = await this.todoListService.GetTodoListAsync(id);

            if (todoList is null)
            {
                return this.NotFound();
            }

            return this.View(new TodoListModel
            {
                Id = todoList.Id,
                Title = todoList.Title,
                Description = todoList.Description,
                OwnerUserId = todoList.OwnerUserId,
            });
        }

        /// <summary>
        /// Updates an existing to-do list.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoListModel model)
        {
            if (model is null || model.OwnerUserId is null)
            {
                return this.BadRequest();
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(id, this.CurrentUserId);

            if (!accessRights.CanManageList)
            {
                return this.Forbid();
            }

            if (!this.ModelState.IsValid)
            {
                model.Id = id;
                return this.View(model);
            }

            await this.todoListService.UpdateTodoListAsync(id, new TodoList
            {
                Id = id,
                Title = model.Title,
                Description = model.Description,
                OwnerUserId = model.OwnerUserId,
            });

            return this.RedirectToAction(nameof(this.Index));
        }

        /// <summary>
        /// Shows the delete confirmation page.
        /// </summary>
        /// <param name="id">The to-do list identifier.</param>
        /// <returns>The delete confirmation view.</returns>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(id, this.CurrentUserId);

            var todoList = await this.todoListService.GetTodoListAsync(id);

            if (!accessRights.CanManageList)
            {
                return this.Forbid();
            }

            if (todoList is null)
            {
                return this.NotFound();
            }

            return this.View(new TodoListModel
            {
                Id = todoList.Id,
                Title = todoList.Title,
                Description = todoList.Description,
                OwnerUserId = todoList.OwnerUserId,
            });
        }

        /// <summary>
        /// Deletes the specified to-do list.
        /// </summary>
        /// <param name="id">The to-do list identifier.</param>
        /// <returns>Redirects to the index page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var accessRights = await this.accessService.GetAccessRightsAsync(id, this.CurrentUserId);

            if (!accessRights.CanManageList)
            {
                return this.Forbid();
            }

            await this.todoListService.DeleteTodoListAsync(id);

            return this.RedirectToAction(nameof(this.Index));
        }
    }
}
