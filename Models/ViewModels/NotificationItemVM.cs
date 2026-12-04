namespace NewsFlow.Models.ViewModels
{
    public class NotificationItemVM
    {
        public int NotificationId { get; set; }

        public int ArticleId { get; set; }

        public string Headline { get; set; }

        public string WriterName { get; set; }
        public bool IsRead { get; set; }
    }
}
