using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;

namespace Stara.InsightsPlatform.Application.Interfaces
{
    public interface IIntegrationAIService
    {
        Task<string> SendPromptAsync(GeminiPromptRequest request);
    }
}