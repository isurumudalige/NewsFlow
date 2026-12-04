namespace NewsFlow.Services.AI.Models;

public class ProcessedNewsQuery
{
    public string? Topic { get; set; }

    public string? Category { get; set; }

    public string? Company { get; set; }

    public string? Location { get; set; }

    public string? DateRange { get; set; }

    public List<string> Keywords { get; set; } = [];
}
