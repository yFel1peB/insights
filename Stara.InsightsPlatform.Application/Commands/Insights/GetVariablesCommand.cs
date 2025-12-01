using MediatR;
using System.Text.Json;
using Stara.InsightsPlatform.Application.Models.Result;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MassTransit.Futures.Contracts;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetVariablesCommand : IRequest<ResultViewModel>
{
    [JsonPropertyName("errors")]
    public Dictionary<string, object> Errors { get; set; } = new Dictionary<string, object>();

    [JsonPropertyName("maquina")]
    public string Maquina { get; set; } = string.Empty;

    [JsonPropertyName("pergunta")]
    public string Pergunta { get; set; } = string.Empty;

    [JsonPropertyName("startDate")]
    public string StartDate { get; set; } = string.Empty;

    [JsonPropertyName("endDate")]
    public string EndDate { get; set; } = string.Empty;

  
}
}