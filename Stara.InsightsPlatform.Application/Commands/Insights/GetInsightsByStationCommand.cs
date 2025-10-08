using MediatR;
using Stara.InsightsPlatform.Application.Models.Result;
using System.ComponentModel.DataAnnotations;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetInsightsByStationCommand : IRequest<ResultViewModel>
    {
        [Required]
        public string Station { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

    
    }
}