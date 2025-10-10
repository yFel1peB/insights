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
            string prompt = $"responda de forma direta, sem usar listas, quebras de linha, blocos de código ou formatação especial. não inclua exemplos de código nem mencione linguagens de programação. mantenha um tom natural, assertivo e completo. não faça perguntas ao final.gere insights sobre a estação {station} considerando o período de {startDate:yyyy-MM-dd} a {endDate:yyyy-MM-dd}";

           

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

                long idPrompt = DateTime.Now.Ticks;
                long idResponse = DateTime.Now.Ticks;
                long idRequest = DateTime.Now.Ticks;

                string filePath = @"C:\\temp\\log_responseAI2.txt";

            

                if (!File.Exists(filePath)) // se o arquivo NÃO existe cria
                {

                    using (StreamWriter responseLog = File.CreateText(filePath))
                    {
                        responseLog.WriteLine("--------------------------------------------------");
                        responseLog.WriteLine($"Id #{idRequest}");
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Id Prompt: #{idPrompt} - [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                        responseLog.WriteLine(prompt);
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Id Response: #{idResponse} - [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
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
                        responseLog.WriteLine($" Id #{idRequest}");
                        responseLog.WriteLine();
                        responseLog.WriteLine($"ID Prompt: #{idPrompt} - [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                        responseLog.WriteLine(prompt);
                        responseLog.WriteLine();
                        responseLog.WriteLine($"ID Response: #{idResponse} - [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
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