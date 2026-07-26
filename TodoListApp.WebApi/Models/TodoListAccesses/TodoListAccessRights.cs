namespace TodoListApp.WebApi.Models.TodoListAccesses
{
    /// <summary>
    /// Represents calculated permissions for a user on a to-do list.
    /// </summary>
    public class TodoListAccessRights
    {
        public bool IsOwner { get; set; }

        public bool IsEditor { get; set; }

        public bool IsViewer { get; set; }

        public bool CanView => this.IsOwner || this.IsEditor || this.IsViewer;

        public bool CanManageList => this.IsOwner;

        public bool CanManageAccess => this.IsOwner;

        public bool CanManageTasks => this.IsOwner || this.IsEditor;
    }
}
