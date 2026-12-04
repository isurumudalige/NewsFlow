using NewsFlow.Models;

namespace NewsFlow.Models.ViewModels
{
    public class EditorDashboardVM
    {
        public int UnreadCount { get; set; }

        public List<NotificationItemVM> Notifications { get; set; }
    }
}