using MediatR;
using Stara.InsightsPlatform.Application.Models.Result;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class PromptGenerationCommand : IRequest<ResultViewModel>
    {
        [JsonPropertyName("pergunta")]
        public string Pergunta { get; set; } = string.Empty;

        [JsonPropertyName("maquina")]
        public string Maquina { get; set; } = string.Empty;

        [JsonPropertyName("top_k")]
        [DefaultValue("5")]
        public int Top_K { get; set; } = 5;

        [JsonPropertyName("logs")]
        [DefaultValue("Conteudo do log sera lido automaticamente")]
        public string Logs { get; set; } = string.Empty;
    }
}
