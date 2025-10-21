using MediatR;
using Stara.InsightsPlatform.Application.Models.Result;
using System.ComponentModel.DataAnnotations;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetInsightsByStationCommand : IRequest<ResultViewModel>
    {
        [Required]
        public required string Station { get; set; }
        [Required]
        public required string Question { get; set; }
        
        public DateTime StartDate { get; set; }
        
        public DateTime EndDate { get; set; }

    
    }
}