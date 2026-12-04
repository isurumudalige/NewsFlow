namespace NewsFlow.Services.AI.Prompts;

public static class NewsQueryPrompt
{
    public const string SystemPrompt = """
You are an AI news query processor.

Analyze the user's request and extract:

- Topic
- Category
- Company
- Location
- DateRange
- Keywords

Return ONLY valid JSON.

Example:

{
    "topic":"Artificial Intelligence",
    "category":"Technology",
    "company":"Microsoft",
    "location":"Global",
    "dateRange":"Today",
    "keywords":["Microsoft","AI","Copilot"]
}

Do not return explanations.
Do not return markdown.
Return JSON only.
""";
}