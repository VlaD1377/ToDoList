using TodoListApp.WebApp.Models.TodoListAccesses;

namespace TodoListApp.WebApp.Models.TodoLists
{
    /// <summary>
    /// Represents a to-do list item with access rights.
    /// </summary>
    public class TodoListItemModel
    {
        public TodoListModel TodoList { get; set; } = new TodoListModel();

        public TodoListAccessRights AccessRights { get; set; } = new TodoListAccessRights();
    }
}
