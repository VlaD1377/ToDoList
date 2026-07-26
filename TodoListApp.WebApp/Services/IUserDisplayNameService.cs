namespace TodoListApp.WebApp.Services
{
    /// <summary>
    /// Provides methods for resolving application user identifiers to display names.
    /// </summary>
    public interface IUserDisplayNameService
    {
        /// <summary>
        /// Gets the display name for the specified user identifier.
        /// </summary>
        string GetDisplayName(string? userId, string currentUserId);

        /// <summary>
        /// Gets display names for the specified user identifiers.
        /// </summary>
        IReadOnlyDictionary<string, string> GetDisplayNames(IEnumerable<string?> userIds, string currentUserId);
    }
}
