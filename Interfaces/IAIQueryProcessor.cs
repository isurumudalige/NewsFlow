using NewsFlow.Models;
using NewsFlow.Services.AI.Models;

namespace NewsFlow.Services.AI;

public interface IAIQueryProcessor
{
    Task<ProcessedNewsQuery> ProcessAsync(string userQuery);
}
