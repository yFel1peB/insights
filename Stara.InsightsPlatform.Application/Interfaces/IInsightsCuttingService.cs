using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Interfaces
{
    public interface IInsightsCuttingService
    {
        Task<ResultViewModel<string>> BuildPromptInsightService(string station, DateTime startDate, DateTime endDate, string question);
    }
}