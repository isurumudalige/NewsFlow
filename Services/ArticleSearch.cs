using NewsFlow.Models; 

namespace NewsFlow.Services;

public static class ArticleSearch
{
    public const string PublishedStatus = "Published";

    public static IQueryable<Article> Search(
        IQueryable<Article> articles, string q, bool hasPremium)
    {
        return articles
            .Where(a => (hasPremium || !a.IsArchived)
                && a.Status == PublishedStatus
                && (a.Headline.Contains(q)
                    || a.ContentSummary.Contains(q)
                    || a.Content.Contains(q)))
            .OrderByDescending(a => a.DateStamp);
    }
}
