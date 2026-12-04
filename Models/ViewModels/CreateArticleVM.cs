namespace NewsFlow.Models.ViewModels
{
    public class CreateArticleVM
    {
        public int Id { get; set; }
        public string Headline { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentSummary { get; set; } = string.Empty;

        public int CategoryId { get; set; } 

        public IFormFile? Image { get; set; }   // for upload image
        public string ImageUrl { get; set; } = string.Empty;      // for preview image
        public string Slug { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

    }
}
