namespace NewsFlow.Models
{
    public class FrontPageViewModel
    {
        public int Id { get; set; }
        public List<Article> LatestHeadlines { get; set; } = new();
        public List<Article> EditorsChoiceNews { get; set; } = new();
        public List<Article> TechnologyNews { get; set; } = new();
        public List<Article> MostPopularNews { get; set; } = new();
        public List<Article> SportsNews { get; set; } = new();
        public List<Article> HealthNews { get; set; } = new();
        
        public int CurrentPage { get; set; }
        public int Likes { get; set; }
        public int Views {  get; set; }

        public string NameDay { get; set; } = string.Empty;

    }
}
