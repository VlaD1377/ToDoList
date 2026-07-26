using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data
{
    /// <summary>
    /// Represents the database context for application data.
    /// </summary>
    public class TodoListDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListDbContext"/> class.
        /// </summary>
        /// <param name="options">The database context options.</param>
        public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the to-do lists table.
        /// </summary>
        public DbSet<TodoListEntity> TodoLists { get; set; }

        /// <summary>
        /// Gets or sets the to-do tasks table.
        /// </summary>
        public DbSet<TodoTaskEntity> TodoTasks { get; set; }

        /// <summary>
        /// Gets or sets the tags table.
        /// </summary>
        public DbSet<TagEntity> Tags { get; set; }

        /// <summary>
        /// Gets or sets the task-tags table.
        /// </summary>
        public DbSet<TaskTagEntity> TaskTags { get; set; }

        /// <summary>
        /// Gets or sets the comments table.
        /// </summary>
        public DbSet<CommentEntity> Comments { get; set; }

        /// <summary>
        /// Gets or sets the to-do list accesses table.
        /// </summary>
        public DbSet<TodoListAccessEntity> TodoListAccesses { get; set; }

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ArgumentNullException.ThrowIfNull(modelBuilder);

            base.OnModelCreating(modelBuilder);

            _ = modelBuilder.Entity<TodoTaskEntity>()
                .HasOne(task => task.TodoList)
                .WithMany(todoList => todoList.Tasks)
                .HasForeignKey(task => task.TodoListId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = modelBuilder.Entity<TaskTagEntity>()
                .HasKey(taskTag => new { taskTag.TodoTaskId, taskTag.TagId });

            _ = modelBuilder.Entity<TaskTagEntity>()
                .HasOne(taskTag => taskTag.TodoTask)
                .WithMany(task => task.TaskTags)
                .HasForeignKey(taskTag => taskTag.TodoTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = modelBuilder.Entity<TaskTagEntity>()
                .HasOne(taskTag => taskTag.Tag)
                .WithMany(tag => tag.TaskTags)
                .HasForeignKey(taskTag => taskTag.TagId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = modelBuilder.Entity<TagEntity>()
                .HasIndex(tag => tag.Name)
                .IsUnique();

            _ = modelBuilder.Entity<CommentEntity>()
                .HasOne(comment => comment.TodoTask)
                .WithMany(task => task.Comments)
                .HasForeignKey(comment => comment.TodoTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = modelBuilder.Entity<CommentEntity>()
                .Property(comment => comment.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            _ = modelBuilder.Entity<TodoListAccessEntity>()
                .HasKey(access => new { access.TodoListId, access.UserId });

            _ = modelBuilder.Entity<TodoListAccessEntity>()
                .HasOne(access => access.TodoList)
                .WithMany(todoList => todoList.Accesses)
                .HasForeignKey(access => access.TodoListId)
                .OnDelete(DeleteBehavior.Cascade);

            _ = modelBuilder.Entity<TodoListAccessEntity>()
                .HasIndex(access => access.UserId);
        }
    }
}
