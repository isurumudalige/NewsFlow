using System.Text.Json;
using NewsFlow.Interfaces;
using NewsFlow.Models.DTOs;

namespace NewsFlow.Services;

public class ExternalNewsService : IExternalNewsService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ExternalNewsService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<List<NewsArticleDto>> SearchAsync(string query)
    {
        var apiKey = _configuration["NewsApi:ApiKey"];
        var baseUrl = _configuration["NewsApi:BaseUrl"];


        _httpClient.DefaultRequestHeaders.Clear();

        _httpClient.DefaultRequestHeaders.Add("User-Agent", "NewsFlow/1.0");

        Console.WriteLine($"Key Exists: {!string.IsNullOrWhiteSpace(apiKey)}");
        Console.WriteLine($"BaseUrl: {baseUrl}");

        var url =
            $"{baseUrl}/everything?" +
            $"q={Uri.EscapeDataString(query)}" +
            $"&language=en" +
            $"&sortBy=publishedAt" +
            $"&pageSize=20" +
            $"&apiKey={apiKey}";

        Console.WriteLine("isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru isuru ");
        Console.WriteLine("News API URL:");
        Console.WriteLine(url);






        var response = await _httpClient.GetAsync(url);

        var responseText = await response.Content.ReadAsStringAsync();

        Console.WriteLine("NewsAPI Response:");
        Console.WriteLine(responseText);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Status: {response.StatusCode}\n\n{responseText}");
        }





        var json =
            await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        var articles =
            new List<NewsArticleDto>();

        if (!document.RootElement.TryGetProperty(
                "articles",
                out var articleArray))
        {
            return articles;
        }

        foreach (var article in articleArray.EnumerateArray())
        {
            articles.Add(new NewsArticleDto
            {
                Title =
                    article.GetProperty("title")
                        .GetString() ?? string.Empty,

                Description =
                    article.GetProperty("description")
                        .GetString() ?? string.Empty,

                Url =
                    article.GetProperty("url")
                        .GetString() ?? string.Empty,

                Source =
                    article.GetProperty("source")
                        .GetProperty("name")
                        .GetString() ?? string.Empty,

                ImageUrl =
                    article.TryGetProperty(
                        "urlToImage",
                        out var image)
                        ? image.GetString() ?? ""
                        : "",

                PublishedAt =
                    article.TryGetProperty(
                        "publishedAt",
                        out var published)
                        ? published.GetDateTime()
                        : null
            });
        }

        return articles;
    }
}