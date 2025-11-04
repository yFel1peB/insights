using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;



namespace Stara.InsightsPlatform.Infrastructure.Services
{
    public class PromptGenerationService : IPromptGeneration
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public PromptGenerationService(HttpClient httpClient, IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<(bool Success, string? Data)> BuildPromptGeneration(string pergunta, string maquina, int top_k)
        {
            var url = _configuration["Python_Service:Host"];

            var payload = new
            {
                pergunta,
                maquina,
                top_k
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, $"Erro {response.StatusCode}: {result}");

            // Salvar log da resposta
            if (!string.IsNullOrEmpty(result))
            {
                long idRequest = DateTime.Now.Ticks;
                string filePath = @"C:\temp\log_PromptGeneration.txt";

                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                using (StreamWriter responseLog = File.AppendText(filePath))
                {
                    responseLog.WriteLine("--------------------------------------------------");
                    responseLog.WriteLine($" #{idRequest} [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                    responseLog.WriteLine();
                    responseLog.WriteLine($"Máquina: {maquina}");
                    responseLog.WriteLine($"Top K: {top_k}");
                    responseLog.WriteLine();
                    responseLog.WriteLine($"Pergunta:");
                    responseLog.WriteLine(pergunta);
                    responseLog.WriteLine();
                    responseLog.WriteLine($"Response:");
                    responseLog.WriteLine(result);
                    responseLog.WriteLine("--------------------------------------------------");
                }

                Console.WriteLine($"Arquivo {filePath} atualizado com sucesso");
            }

            return (true, result);
        }
    }
}
