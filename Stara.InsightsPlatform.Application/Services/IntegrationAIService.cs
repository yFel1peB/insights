using Microsoft.Extensions.Logging;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Infrastructure.GeminiAIClient;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;
using System.IO;

namespace Stara.InsightsPlatform.Application.Services
{
    public class IntegrationAIService : IIntegrationAIService
    {
        private readonly ILogger _logger;
        private readonly GeminiAIClient _aiClient;

        public IntegrationAIService(ILogger<IntegrationAIService> logger, GeminiAIClient geminiAIClient)
        {
            _logger = logger;
            _aiClient = geminiAIClient;
        }


        /// <summary>
        /// Envia um prompt para a API do Gemini e retorna a resposta do modelo.
        /// </summary>
        public async Task<string> SendPromptAsync(GeminiPromptRequest request)
        {
            try
            {
                _logger.LogInformation("Enviando prompt para Gemini. Modelo: {Model}", request.Model);

                
                var response = await _aiClient.GenerateContentAsync(request.Prompt, request.Model);

                // await Task.Delay(TimeSpan.FromMinutes(5)); // Simula um processamento demorado (5 minutos)

                _logger.LogInformation("Resposta recebida do Gemini com sucesso.");
                

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao enviar prompt para o Gemini");
                throw;
            }
        }
    }
}