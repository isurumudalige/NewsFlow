namespace NewsFlow.Models.ViewModels
{
    public class NewsletterPreferencesViewModel
    {
        public List<Category> Categories { get; set; } = new List<Category>();

        public List<int> SelectedCategoryIds { get; set; } = new List<int>();
        public List<Article> PreviewArticles { get; set; } = new();
    }
}
