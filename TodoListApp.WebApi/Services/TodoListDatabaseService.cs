using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.Models.TodoLists;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides database operations for to-do lists.
    /// </summary>
    public class TodoListDatabaseService : ITodoListDatabaseService
    {
        private readonly TodoListDbContext context;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
        /// </summary>
        public TodoListDatabaseService(TodoListDbContext context)
        {
            this.context = context;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoList>> GetTodoListsAsync(string userId, int pageNumber, int pageSize)
        {
            return await this.context.TodoLists
                .AsNoTracking()
                .Where(todoList =>
                    todoList.OwnerUserId == userId ||
                    todoList.Accesses.Any(access => access.UserId == userId))
                .OrderBy(todoList => todoList.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(todoList => new TodoList
                {
                    Id = todoList.Id,
                    Title = todoList.Title,
                    Description = todoList.Description,
                    OwnerUserId = todoList.OwnerUserId,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<TodoList?> GetTodoListAsync(int id)
        {
            return await this.context.TodoLists
                .AsNoTracking()
                .Where(todoList => todoList.Id == id)
                .Select(todoList => new TodoList
                {
                    Id = todoList.Id,
                    Title = todoList.Title,
                    Description = todoList.Description,
                    OwnerUserId = todoList.OwnerUserId,
                })
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public Task<TodoList> CreateTodoListAsync(TodoList todoList)
        {
            ArgumentNullException.ThrowIfNull(todoList);

            return this.CreateTodoListCoreAsync(todoList);
        }

        /// <inheritdoc/>
        public Task<bool> UpdateTodoListAsync(int id, TodoList todoList)
        {
            ArgumentNullException.ThrowIfNull(todoList);

            return this.UpdateTodoListCoreAsync(id, todoList);
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteTodoListAsync(int id)
        {
            var entity = await this.context.TodoLists.FindAsync(id);

            if (entity is null)
            {
                return false;
            }

            _ = this.context.TodoLists.Remove(entity);
            _ = await this.context.SaveChangesAsync();

            return true;
        }

        private async Task<TodoList> CreateTodoListCoreAsync(TodoList todoList)
        {
            var entity = new TodoListEntity
            {
                Title = todoList.Title,
                Description = todoList.Description,
                OwnerUserId = todoList.OwnerUserId,
            };

            _ = this.context.TodoLists.Add(entity);
            _ = await this.context.SaveChangesAsync();

            return new TodoList
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                OwnerUserId = entity.OwnerUserId,
            };
        }

        private async Task<bool> UpdateTodoListCoreAsync(int id, TodoList todoList)
        {
            var entity = await this.context.TodoLists.FindAsync(id);

            if (entity is null)
            {
                return false;
            }

            entity.Title = todoList.Title;
            entity.Description = todoList.Description;

            _ = await this.context.SaveChangesAsync();

            return true;
        }
    }
}
