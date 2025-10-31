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

         public Dictionary<string, object>? Variables { get; set; }
    
    }
}