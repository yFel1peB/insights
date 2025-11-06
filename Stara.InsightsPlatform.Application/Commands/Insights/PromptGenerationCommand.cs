using MediatR;
using Stara.InsightsPlatform.Application.Models.Result;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class PromptGenerationCommand : IRequest<ResultViewModel>
    {
        [JsonPropertyName("pergunta")]
        public string Pergunta { get; set; } = String.Empty;

        [JsonPropertyName("maquina")]
        public string Maquina { get; set; } = String.Empty;

        [JsonPropertyName("top_k")]
        public int Top_K { get; set; } = 5;

        

    }
}
