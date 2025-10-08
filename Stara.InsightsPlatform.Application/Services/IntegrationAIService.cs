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

                await Task.Delay(10000); //adicionado um timer para gerar a resposta

                var response = await _aiClient.GenerateContentAsync(request.Prompt, request.Model);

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