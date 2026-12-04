//using Azure;
using Azure.AI.OpenAI;
using NewsFlow.Interfaces;
using NewsFlow.Models.DTOs;

//using OpenAI.Chat;
//using OpenAI;
//using OpenAI.Responses;
//using System.ClientModel;
using OpenAI.Responses;
using System.ClientModel;
using System.Text.Json;

#pragma warning disable OPENAI001

namespace NewsFlow.Services
{
    public class AiSummaryService : IAiSummaryService
    {
        private readonly IConfiguration _configuration;

        public AiSummaryService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        

        public async Task<ArticleSummaryDto> GenerateSummaryAsync(string articleContent)
        {
            var endpoint = _configuration["AzureOpenAI:Endpoint"];
            var apiKey = _configuration["AzureOpenAI:ApiKey"];
            var deployment = _configuration["AzureOpenAI:DeploymentName"];

            ResponsesClient client = new(
                new ApiKeyCredential(apiKey),
                new ResponsesClientOptions
                {
                    Endpoint = new Uri(endpoint)
                });

            CreateResponseOptions options = new()
            {
                Model = deployment,
                InputItems =
                {

                    ResponseItem.CreateUserMessageItem(
                    $@"Return ONLY JSON.

                    {{
                        ""summary"": ""short summary"",
                        ""bullets"": [
                            ""point1"",
                            ""point2"",
                            ""point3""
                        ]
                    }}

                    Article:
                    {articleContent}")


                }
            };


            ResponseResult response =
                await client.CreateResponseAsync(options);




            var resultText = response.GetOutputText();

            try
            {
                var result = JsonSerializer.Deserialize<ArticleSummaryDto>(
                    resultText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result == null)
                {
                    return new ArticleSummaryDto
                    {
                        Summary = "Deserialize returned null"
                    };
                }

                return result;
            }
            catch (Exception ex)
            {
                return new ArticleSummaryDto
                {
                    Summary = ex.Message
                };
            }


        }

    }
}
