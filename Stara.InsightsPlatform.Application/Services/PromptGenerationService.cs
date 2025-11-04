using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using Stara.InsightsPlatform.Infrastructure.GeminiAIClient.Models;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;
using Stara.InsightsPlatform.Application.Commands.Insights;
using Stara.InsightsPlatform.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Microsoft.IdentityModel.Tokens;

namespace Stara.InsightsPlatform.Infrastructure.GeminiAIClient
{
    public class PromptGenerationService : IPromptGeneration
    {
        private readonly string _retrievalApiUrl;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public PromptGenerationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            // Não lançar na construção — registra vazio e deixe os métodos lidarem com configuração ausente
            _apiKey = configuration["Gemini:ApiKey"] ?? string.Empty;

            // aceitar ambas formas caso haja variação no appsettings
            _retrievalApiUrl = @"https://felipe-rag-retrieval-api-e4gpg9a5fnfdagcm.brazilsouth-01.azurewebsites.net/retrieve_context";

                    

            Console.WriteLine("A chave esta errada da URL");
        }

        // { changed code } - wrapper esperado pela interface (ajuste a assinatura se IPromptGeneration for diferente)
        public async Task<(bool Success, string? Data)> BuildPromptGeneration(string pergunta, string maquina, int top_k = 5)
        {
            if (string.IsNullOrWhiteSpace(_retrievalApiUrl))
                return (false, "URL da API de Recuperação (Python_Service:Host) não configurada.");

            try
            {
                var (respostaFinal, contexto) = await GenerateAnswerFromRagAsync(pergunta, maquina, top_k);
                return (true, respostaFinal);
            }
            catch (Exception ex)
            {
                // Não vaze stack trace em produção, mas devolve mensagem curta para debug local
                Console.WriteLine($"Erro em BuildPromptGeneration: {ex}");
                return (false, ex.Message);
            }
        }

        public async Task<(string respostaFinal, List<RetrievalContextItem> contextoUsado)>
            GenerateAnswerFromRagAsync(string pergunta, string maquina, int topK = 5)
        {
            var contextoRecuperado = await CallRetrieverApiAsync(pergunta, maquina, topK);



            if (contextoRecuperado == null || !contextoRecuperado.Any())
                return ("Não foi possível encontrar informações relevantes nos manuais", new List<RetrievalContextItem>());

            var contextoStr = string.Join("\n\n", contextoRecuperado.Select(item => item.Conteudo));

            var promptFinal = $"""
            Você é um assistente técnico especializado...
            [Voce é um assistente tecnico]
            
            Baseando-se EXCLUSIVAMENTE no contexto abaixo, responda a pergunta. Resposta sempre em Português-BR
           

            Contexto:
            ---
            {contextoStr}
            ---
            Pergunta: {pergunta}
            """;

            var respostaGemini = await GenerateContentAsync(promptFinal);
            return (respostaGemini, contextoRecuperado);
        }

        private async Task<List<RetrievalContextItem>> CallRetrieverApiAsync(string pergunta, string maquina, int top_k)
        {
            var requestPayload = new PromptGenerationCommand
            {
                Pergunta = pergunta,
                Maquina = maquina,
                Top_K = top_k
            };

            try
            {
                using var response = await _httpClient.PostAsJsonAsync(_retrievalApiUrl, requestPayload);
                response.EnsureSuccessStatusCode();

                var responseData = await response.Content.ReadFromJsonAsync<RetrievalResponse>();

                return responseData?.ContextoRecuperado ?? new List<RetrievalContextItem>();
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Erro HTTP ao chamar API de Recuperação: {e.Message}");
                return new List<RetrievalContextItem>();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erro inesperado ao chamar a API de Recuperação: {e.Message}");
                return new List<RetrievalContextItem>();
            }
        }

        public async Task<string> GenerateContentAsync(string prompt, string model = "gemini-2.0-flash")
        {
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}"
            )
            {
                Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            };

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            try
            {
                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                // parsing defensivo: verifique se propriedades existem antes de buscar
                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0 &&
                    candidates[0].TryGetProperty("content", out var content) &&
                    content.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0 &&
                    parts[0].TryGetProperty("text", out var textElem))
                {
                    return textElem.GetString() ?? string.Empty;
                }

                Console.WriteLine("Resposta Gemini com formato inesperado: " + json);
                return string.Empty;
            }
            catch (JsonException je)
            {
                Console.WriteLine($"Erro ao parsear resposta Gemini: {je.Message}");
                return string.Empty;
            }
        }
    }
}
