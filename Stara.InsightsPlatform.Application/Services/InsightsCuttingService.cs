using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;

namespace Stara.InsightsPlatform.Application.Services
{
    public class InsightsCuttingService : IInsightsCuttingService
    {
        readonly IInsightsCacheRedis _insightsCacheRedis;

        readonly IIntegrationAIService _integrationAIService;
        public InsightsCuttingService(IInsightsCacheRedis insightsCacheRedis, IIntegrationAIService integrationAIService)
        {
            _insightsCacheRedis = insightsCacheRedis;
            _integrationAIService = integrationAIService;
        }

        public async Task<ResultViewModel<string>> BuildPromptInsightService(string station, DateTime startDate, DateTime endDate)
        {
            // Verificar se há dados em cache
            var cachedData = await _insightsCacheRedis.GetCachedInsightAsync(station);

            if (cachedData != null && cachedData.TryGetValue(station, out var cachedValue))
            {
                return ResultViewModel<string>.Sucess(cachedValue.ToString(), "Dados obtidos do cache");
            }

            // Lógica para construir o prompt
            string prompt = $"Gere um relatório detalhado sobre a eficiência operacional da estação {station} entre {startDate:yyyy-MM-dd} e {endDate:yyyy-MM-dd}. Inclua métricas de desempenho, tempos de inatividade e sugestões de melhoria.";

            var request = new GeminiPromptRequest
            {
                Prompt = prompt,
                Model = "gemini-2.0-flash",
                Context = null
            }
            ;


            // Enviar o prompt para o serviço de IA
            var resultAI = await _integrationAIService.SendPromptAsync(request);  

            if (resultAI != null)
            {
                return ResultViewModel<string>.Sucess(resultAI, "Dados obtidos da API externa");
            }
            else
            {
                return ResultViewModel<string>.Error("Erro ao obter resposta do serviço de IA", 500);
            }
        }
    }
}