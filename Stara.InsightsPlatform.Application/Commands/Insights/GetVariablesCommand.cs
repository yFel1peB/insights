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

        public Dictionary<string, object>? Errors { get; set; }
        

        [JsonPropertyName("maquina")]
         public string Maquina { get; set; }

        [JsonPropertyName("pergunta")]
        public string Pergunta { get; set; } 

        [JsonPropertyName("startDate")]  
        public DateTime StartDate { get; set; }
        
        [JsonPropertyName("endDate")]
        public DateTime EndDate { get; set; }

    }
}