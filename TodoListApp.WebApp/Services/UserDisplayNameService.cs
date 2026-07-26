using Microsoft.AspNetCore.Identity;
using TodoListApp.WebApp.Models.Users;

namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides display names for application users.
    /// </summary>
    public class UserDisplayNameService : IUserDisplayNameService
    {
        private const string CurrentUserDisplayName = "You";

        private readonly UserManager<ApplicationUser> userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDisplayNameService"/> class.
        /// </summary>
        public UserDisplayNameService(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        /// <inheritdoc/>
        public string GetDisplayName(string? userId, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return string.Empty;
            }

            if (userId == currentUserId)
            {
                return CurrentUserDisplayName;
            }

            var user = this.userManager.Users.FirstOrDefault(item => item.Id == userId);

            return user?.Email ?? user?.UserName ?? userId;
        }

        /// <inheritdoc/>
        public IReadOnlyDictionary<string, string> GetDisplayNames(IEnumerable<string?> userIds, string currentUserId)
        {
            ArgumentNullException.ThrowIfNull(userIds);

            var ids = userIds
                .Where(userId => !string.IsNullOrWhiteSpace(userId))
                .Select(userId => userId!)
                .Distinct(StringComparer.Ordinal)
                .ToHashSet(StringComparer.Ordinal);

            if (ids.Count == 0)
            {
                return new Dictionary<string, string>();
            }

            var displayNames = this.userManager.Users
                .Where(user => ids.Contains(user.Id))
                .ToDictionary(
                    user => user.Id,
                    user => user.Email ?? user.UserName ?? user.Id,
                    StringComparer.Ordinal);

            if (ids.Contains(currentUserId))
            {
                displayNames[currentUserId] = CurrentUserDisplayName;
            }

            foreach (var id in ids)
            {
                _ = displayNames.TryAdd(id, id);
            }

            return displayNames;
        }
    }
}
