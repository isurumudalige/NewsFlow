namespace NewsFlow.Models.ViewModels
{
    public class PendingArticleVM
    {
        public int Id { get; set; }
        public string Headline { get; set; }
        public string WriterEmail { get; set; }
        public string WriterName { get; set; }
        public string CategoryName { get; set; }
        public DateTime DateStamp { get; set; }
    }
}
