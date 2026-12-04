using Azure;
using Azure.AI.OpenAI;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using NewsFlow.Services.AI;
using NewsFlow.Services.AI.Models;
using NewsFlow.Services.AI.Prompts;

using System.Text.Json;

namespace NewsFlow.Services;

public class AIQueryProcessor : IAIQueryProcessor
{


    public Task<ProcessedNewsQuery> ProcessAsync(string userQuery)
    {
        return Task.FromResult(new ProcessedNewsQuery
        {
            
        });
    }
}