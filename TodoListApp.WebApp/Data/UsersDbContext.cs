using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApp.Models.Users;

namespace TodoListApp.WebApp.Data
{
    /// <summary>
    /// Represents the database context for application users.
    /// </summary>
    public class UsersDbContext : IdentityDbContext<ApplicationUser>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UsersDbContext"/> class.
        /// </summary>
        public UsersDbContext(DbContextOptions<UsersDbContext> options)
            : base(options)
        {
        }
    }
}
