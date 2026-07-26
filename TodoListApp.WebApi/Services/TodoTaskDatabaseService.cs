using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.Models.TodoTasks;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides database operations for to-do tasks.
    /// </summary>
    public class TodoTaskDatabaseService : ITodoTaskDatabaseService
    {
        private const string DefaultAssigneeUserId = "default-user";
        private const string SortByTitle = "title";
        private const string SortByDueDate = "dueDate";

        private readonly TodoListDbContext context;

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoTaskDatabaseService"/> class.
        /// </summary>
        public TodoTaskDatabaseService(TodoListDbContext context)
        {
            this.context = context;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> GetTasksAsync(int todoListId, int pageNumber, int pageSize)
        {
            return await this.context.TodoTasks
                .AsNoTracking()
                .Include(task => task.TodoList)
                .Where(task => task.TodoListId == todoListId)
                .OrderBy(task => task.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(task => ToModel(task))
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<TodoTask?> GetTaskAsync(int todoListId, int taskId)
        {
            return await this.context.TodoTasks
                .AsNoTracking()
                .Include(task => task.TodoList)
                .Where(task => task.TodoListId == todoListId && task.Id == taskId)
                .Select(task => ToModel(task))
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public Task<TodoTask> CreateTaskAsync(int todoListId, TodoTask task)
        {
            ArgumentNullException.ThrowIfNull(task);

            return this.CreateTaskCoreAsync(todoListId, task);
        }

        /// <inheritdoc/>
        public Task<bool> UpdateTaskAsync(int todoListId, int taskId, TodoTask task)
        {
            ArgumentNullException.ThrowIfNull(task);

            return this.UpdateTaskCoreAsync(todoListId, taskId, task);
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteTaskAsync(int todoListId, int taskId)
        {
            var entity = await this.context.TodoTasks.FirstOrDefaultAsync(item => item.TodoListId == todoListId && item.Id == taskId);

            if (entity is null)
            {
                return false;
            }

            _ = this.context.TodoTasks.Remove(entity);
            _ = await this.context.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> GetAssignedTasksAsync(
            string assigneeUserId,
            TodoTaskStatus? status,
            string? sortBy,
            int pageNumber,
            int pageSize)
        {
            IQueryable<TodoTaskEntity> query = this.context.TodoTasks
                .AsNoTracking()
                .Where(task => task.AssigneeUserId == assigneeUserId);

            if (status.HasValue)
            {
                query = query.Where(task => task.Status == status.Value);
            }
            else
            {
                query = query.Where(task => task.Status != TodoTaskStatus.Completed);
            }

            query = sortBy switch
            {
                SortByTitle => query.OrderBy(task => task.Title),
                SortByDueDate => query.OrderBy(task => task.DueDate),
                _ => query.OrderBy(task => task.Id),
            };

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(task => new TodoTask
                {
                    Id = task.Id,
                    TodoListId = task.TodoListId,
                    TodoListTitle = task.TodoList.Title,
                    Title = task.Title,
                    Description = task.Description,
                    CreatedAt = task.CreatedAt,
                    DueDate = task.DueDate,
                    Status = task.Status,
                    AssigneeUserId = task.AssigneeUserId,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateTaskStatusAsync(int taskId, TodoTaskStatus status)
        {
            var task = await this.context.TodoTasks.FindAsync(taskId);

            if (task is null)
            {
                return false;
            }

            task.Status = status;

            _ = await this.context.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> SearchTasksAsync(
            string userId,
            string? title,
            DateTime? createdDate,
            DateTime? dueDate,
            int pageNumber,
            int pageSize)
        {
            IQueryable<TodoTaskEntity> query = this.context.TodoTasks
                .AsNoTracking()
                .Where(task =>
                    task.TodoList.OwnerUserId == userId ||
                    task.TodoList.Accesses.Any(access => access.UserId == userId));

            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(task => task.Title.Contains(title));
            }

            if (createdDate.HasValue)
            {
                DateTime date = createdDate.Value.Date;

                query = query.Where(task => task.CreatedAt.Date == date);
            }

            if (dueDate.HasValue)
            {
                DateTime date = dueDate.Value.Date;

                query = query.Where(task => task.DueDate.HasValue && task.DueDate.Value.Date == date);
            }

            return await query
                .OrderBy(task => task.DueDate)
                .ThenBy(task => task.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(task => new TodoTask
                {
                    Id = task.Id,
                    TodoListId = task.TodoListId,
                    TodoListTitle = task.TodoList.Title,
                    Title = task.Title,
                    Description = task.Description,
                    CreatedAt = task.CreatedAt,
                    DueDate = task.DueDate,
                    Status = task.Status,
                    AssigneeUserId = task.AssigneeUserId,
                })
                .ToListAsync();
        }

        /// <summary>
        /// Maps a <see cref="TodoTaskEntity"/> object to a <see cref="TodoTask"/> model.
        /// </summary>
        private static TodoTask ToModel(TodoTaskEntity entity)
        {
            return new TodoTask
            {
                Id = entity.Id,
                TodoListId = entity.TodoListId,
                TodoListTitle = entity.TodoList?.Title ?? string.Empty,
                Title = entity.Title,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                DueDate = entity.DueDate,
                Status = entity.Status,
                AssigneeUserId = entity.AssigneeUserId,
            };
        }

        private async Task<TodoTask> CreateTaskCoreAsync(int todoListId, TodoTask task)
        {
            var todoList = await this.context.TodoLists
                .AsNoTracking()
                .FirstOrDefaultAsync(todoList => todoList.Id == todoListId);

            if (todoList is null)
            {
                throw new InvalidOperationException("The specified to-do list does not exist.");
            }

            var entity = new TodoTaskEntity
            {
                TodoListId = todoListId,
                Title = task.Title,
                Description = task.Description,
                CreatedAt = DateTime.UtcNow,
                DueDate = task.DueDate,
                Status = task.Status,
                AssigneeUserId = string.IsNullOrWhiteSpace(task.AssigneeUserId)
                    ? DefaultAssigneeUserId
                    : task.AssigneeUserId,
            };

            _ = this.context.TodoTasks.Add(entity);
            _ = await this.context.SaveChangesAsync();

            return new TodoTask
            {
                Id = entity.Id,
                TodoListId = entity.TodoListId,
                TodoListTitle = todoList.Title,
                Title = entity.Title,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                DueDate = entity.DueDate,
                Status = entity.Status,
                AssigneeUserId = entity.AssigneeUserId,
            };
        }

        private async Task<bool> UpdateTaskCoreAsync(int todoListId, int taskId, TodoTask task)
        {
            var entity = await this.context.TodoTasks.FirstOrDefaultAsync(item => item.TodoListId == todoListId && item.Id == taskId);

            if (entity is null)
            {
                return false;
            }

            entity.Title = task.Title;
            entity.Description = task.Description;
            entity.DueDate = task.DueDate;
            entity.Status = task.Status;

            if (!string.IsNullOrWhiteSpace(task.AssigneeUserId))
            {
                entity.AssigneeUserId = task.AssigneeUserId;
            }

            _ = await this.context.SaveChangesAsync();

            return true;
        }
    }
}
