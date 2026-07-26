using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.Models.Tags;
using TodoListApp.WebApi.Models.TodoTasks;

namespace TodoListApp.WebApi.Services
{
    /// <summary>
    /// Provides database operations for task tags.
    /// </summary>
    public class TagDatabaseService : ITagDatabaseService
    {
        private readonly TodoListDbContext context;

        /// <summary>
        /// Initializes a new instance of the <see cref="TagDatabaseService"/> class.
        /// </summary>
        public TagDatabaseService(TodoListDbContext context)
        {
            this.context = context;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Tag>> GetTaskTagsAsync(int todoListId, int taskId)
        {
            return await this.context.TaskTags
                .AsNoTracking()
                .Where(taskTag =>
                    taskTag.TodoTaskId == taskId &&
                    taskTag.TodoTask.TodoListId == todoListId)
                .OrderBy(taskTag => taskTag.Tag.Name)
                .Select(taskTag => new Tag
                {
                    Id = taskTag.Tag.Id,
                    Name = taskTag.Tag.Name,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Tag>> GetTagsAsync(int pageNumber, int pageSize)
        {
            return await this.context.Tags
                .AsNoTracking()
                .OrderBy(tag => tag.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(tag => new Tag
                {
                    Id = tag.Id,
                    Name = tag.Name,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<TodoTask>> GetTasksByTagAsync(int tagId, string userId, int pageNumber, int pageSize)
        {
            return await this.context.TaskTags
                .AsNoTracking()
                .Where(taskTag =>
                    taskTag.TagId == tagId &&
                    (taskTag.TodoTask.TodoList.OwnerUserId == userId ||
                     taskTag.TodoTask.TodoList.Accesses.Any(access => access.UserId == userId)))
                .OrderBy(taskTag => taskTag.TodoTask.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(taskTag => new TodoTask
                {
                    Id = taskTag.TodoTask.Id,
                    TodoListId = taskTag.TodoTask.TodoListId,
                    TodoListTitle = taskTag.TodoTask.TodoList.Title,
                    Title = taskTag.TodoTask.Title,
                    Description = taskTag.TodoTask.Description,
                    CreatedAt = taskTag.TodoTask.CreatedAt,
                    DueDate = taskTag.TodoTask.DueDate,
                    Status = taskTag.TodoTask.Status,
                    AssigneeUserId = taskTag.TodoTask.AssigneeUserId,
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public Task<Tag> AddTagToTaskAsync(int todoListId, int taskId, string tagName)
        {
            ArgumentNullException.ThrowIfNull(tagName);

            return this.AddTagToTaskCoreAsync(todoListId, taskId, tagName);
        }

        /// <inheritdoc/>
        public async Task<bool> RemoveTagFromTaskAsync(int todoListId, int taskId, int tagId)
        {
            var relation = await this.context.TaskTags.FirstOrDefaultAsync(taskTag =>
                taskTag.TodoTaskId == taskId &&
                taskTag.TagId == tagId &&
                taskTag.TodoTask.TodoListId == todoListId);

            if (relation is null)
            {
                return false;
            }

            _ = this.context.TaskTags.Remove(relation);
            _ = await this.context.SaveChangesAsync();

            return true;
        }

        private async Task<Tag> AddTagToTaskCoreAsync(int todoListId, int taskId, string tagName)
        {
            var taskExists = await this.context.TodoTasks.AnyAsync(task => task.Id == taskId && task.TodoListId == todoListId);

            if (!taskExists)
            {
                throw new InvalidOperationException("Specified task does not exist.");
            }

            string normalizedTagName = tagName.Trim();
            var tag = await this.context.Tags.FirstOrDefaultAsync(item => item.Name == normalizedTagName);

            if (tag is null)
            {
                tag = new TagEntity
                {
                    Name = normalizedTagName,
                };

                _ = this.context.Tags.Add(tag);
                _ = await this.context.SaveChangesAsync();
            }

            var relationExists = await this.context.TaskTags.AnyAsync(taskTag => taskTag.TodoTaskId == taskId && taskTag.TagId == tag.Id);

            if (!relationExists)
            {
                _ = this.context.TaskTags.Add(new TaskTagEntity
                {
                    TodoTaskId = taskId,
                    TagId = tag.Id,
                });

                _ = await this.context.SaveChangesAsync();
            }

            return new Tag
            {
                Id = tag.Id,
                Name = tag.Name,
            };
        }
    }
}
