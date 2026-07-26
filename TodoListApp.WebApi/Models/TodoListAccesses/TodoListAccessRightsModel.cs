namespace TodoListApp.WebApi.Models.TodoListAccesses
{
    /// <summary>
    /// Represents calculated permissions API model.
    /// </summary>
    public class TodoListAccessRightsModel
    {
        public bool IsOwner { get; set; }

        public bool IsEditor { get; set; }

        public bool IsViewer { get; set; }

        public bool CanView { get; set; }

        public bool CanManageList { get; set; }

        public bool CanManageAccess { get; set; }

        public bool CanManageTasks { get; set; }
    }
}
