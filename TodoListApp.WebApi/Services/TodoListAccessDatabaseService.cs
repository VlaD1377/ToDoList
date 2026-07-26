using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.Models.TodoListAccesses;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides database operations for to-do list access management.
    /// </summary>
    public class TodoListAccessDatabaseService : ITodoListAccessDatabaseService
    {
        private readonly TodoListDbContext context;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListAccessDatabaseService"/> class.
        /// </summary>
        public TodoListAccessDatabaseService(TodoListDbContext context)
        {
            this.context = context;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoListAccess>> GetAccessesAsync(int todoListId)
        {
            return await this.context.TodoListAccesses
                .AsNoTracking()
                .Where(access => access.TodoListId == todoListId)
                .OrderBy(access => access.UserId)
                .Select(access => new TodoListAccess
                {
                    TodoListId = access.TodoListId,
                    UserId = access.UserId,
                    Role = access.Role,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public Task<TodoListAccess> GrantAccessAsync(TodoListAccess access)
        {
            ArgumentNullException.ThrowIfNull(access);

            return this.GrantAccessCoreAsync(access);
        }

        /// <inheritdoc/>
        public Task<bool> UpdateAccessAsync(TodoListAccess access)
        {
            ArgumentNullException.ThrowIfNull(access);

            return this.UpdateAccessCoreAsync(access);
        }

        /// <inheritdoc/>
        public async Task<bool> RevokeAccessAsync(int todoListId, string userId)
        {
            var entity = await this.context.TodoListAccesses.FindAsync(todoListId, userId);

            if (entity is null)
            {
                return false;
            }

            _ = this.context.TodoListAccesses.Remove(entity);

            _ = await this.context.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<TodoListAccessRights> GetAccessRightsAsync(int todoListId, string userId)
        {
            var ownerUserId = await this.context.TodoLists
                .AsNoTracking()
                .Where(todoList => todoList.Id == todoListId)
                .Select(todoList => todoList.OwnerUserId)
                .FirstOrDefaultAsync();

            if (ownerUserId is null)
            {
                return new TodoListAccessRights();
            }

            if (ownerUserId == userId)
            {
                return new TodoListAccessRights
                {
                    IsOwner = true,
                };
            }

            var role = await this.context.TodoListAccesses
                .AsNoTracking()
                .Where(access => access.TodoListId == todoListId && access.UserId == userId)
                .Select(access => (TodoListAccessRole?)access.Role)
                .FirstOrDefaultAsync();

            return new TodoListAccessRights
            {
                IsEditor = role == TodoListAccessRole.Editor,
                IsViewer = role == TodoListAccessRole.Viewer,
            };
        }

        private async Task<TodoListAccess> GrantAccessCoreAsync(TodoListAccess access)
        {
            var todoListExists = await this.context.TodoLists.AnyAsync(todoList => todoList.Id == access.TodoListId);

            if (!todoListExists)
            {
                throw new InvalidOperationException("The specified to-do list does not exist.");
            }

            var entity = await this.context.TodoListAccesses.FindAsync(access.TodoListId, access.UserId);

            if (entity is null)
            {
                entity = new TodoListAccessEntity
                {
                    TodoListId = access.TodoListId,
                    UserId = access.UserId,
                    Role = access.Role,
                };

                _ = this.context.TodoListAccesses.Add(entity);
            }
            else
            {
                entity.Role = access.Role;
            }

            _ = await this.context.SaveChangesAsync();

            return new TodoListAccess
            {
                TodoListId = entity.TodoListId,
                UserId = entity.UserId,
                Role = entity.Role,
            };
        }

        private async Task<bool> UpdateAccessCoreAsync(TodoListAccess access)
        {
            var entity = await this.context.TodoListAccesses.FindAsync(access.TodoListId, access.UserId);

            if (entity is null)
            {
                return false;
            }

            entity.Role = access.Role;

            _ = await this.context.SaveChangesAsync();

            return true;
        }
    }
}
