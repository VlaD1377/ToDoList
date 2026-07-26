namespace TodoListApp.WebApp.Models.TodoListAccesses
{
    /// <summary>
    /// Represents calculated access rights received from the Web API.
    /// </summary>
    public class TodoListAccessRightsWebApiModel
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
