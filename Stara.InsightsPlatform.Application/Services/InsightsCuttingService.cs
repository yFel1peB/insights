using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;
using Stara.InsightsPlatform.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.Extensions.Options;

namespace Stara.InsightsPlatform.Application.Services
{
    public class InsightsCuttingService : IInsightsCuttingService
    {
        readonly IInsightsCacheRedis _insightsCacheRedis;
        readonly IIntegrationAIService _integrationAIService;
        private readonly IOptions<LLMOptions> _llmOptions;

        public InsightsCuttingService(
            IConfiguration configuration,
            IInsightsCacheRedis insightsCacheRedis,
            IIntegrationAIService integrationAIService,
            IOptions<LLMOptions> llmOptions)
        {
            _insightsCacheRedis = insightsCacheRedis;
            _integrationAIService = integrationAIService;
            _llmOptions = llmOptions;
        }
        
        public async Task<ResultViewModel<string>> BuildPromptInsightService(string station, DateTime startDate, DateTime endDate, string question)
        {
            // Verificar se há dados em cache
            var cachedData = await _insightsCacheRedis.GetCachedInsightAsync(station);

            if (cachedData != null && cachedData.TryGetValue(station, out var cachedValue))
            {
                return ResultViewModel<string>.Sucess(cachedValue.ToString(), "Dados obtidos do cache");
            }

            // template do appsettings
            string template = _llmOptions.Value.Prompt;

            //  variáveis do template
            string prompt = template
                .Replace("{question}", question)
                .Replace("{station}", station)
                .Replace("{startDate:yyyy-MM-dd}", startDate.ToString("yyyy-MM-dd"))
                .Replace("{endDate:yyyy-MM-dd}", endDate.ToString("yyyy-MM-dd"));

            // prompt montado na requisição appsettings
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
                long idRequest = DateTime.Now.Ticks;

                string filePath = @"C:\\temp\\log_responseAI.txt";

                if (!File.Exists(filePath)) // se o arquivo NÃO existe cria
                {

                    using (StreamWriter responseLog = File.CreateText(filePath))
                    {
                        responseLog.WriteLine("--------------------------------------------------");
                        responseLog.WriteLine($" #{idRequest} [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Prompt:");
                        responseLog.WriteLine(question);
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Response:");
                        responseLog.WriteLine(resultAI);
                        responseLog.WriteLine("--------------------------------------------------");
                    }
                    Console.WriteLine($"Arquivo {filePath} criado com sucesso");
                }
                else // se já existe apenas adiciona
                {

                    using (StreamWriter responseLog = File.AppendText(filePath))
                    {
                        responseLog.WriteLine("--------------------------------------------------");
                        responseLog.WriteLine($" #{idRequest} [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Prompt:");
                        responseLog.WriteLine(question);
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Response:");
                        responseLog.WriteLine(resultAI);
                        responseLog.WriteLine("--------------------------------------------------");                     
                    }


                    Console.WriteLine($"Arquivo {filePath} atualizado com sucesso");
                }

                return ResultViewModel<string>.Sucess(resultAI, "Dados obtidos da API externa");
            }
            else
            {
                return ResultViewModel<string>.Error("Erro ao obter resposta do serviço de IA", 500);
            }
        }
    }
}