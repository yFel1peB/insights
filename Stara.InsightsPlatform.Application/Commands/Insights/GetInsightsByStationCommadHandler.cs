using MassTransit.Futures.Contracts;
using MediatR;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetInsightsByStationCommadHandler : IRequestHandler<GetInsightsByStationCommand, ResultViewModel>
    {

        private readonly IInsightsCuttingService _insightsCuttingService;
        public GetInsightsByStationCommadHandler(IInsightsCuttingService insightsCuttingService)
        {
            _insightsCuttingService = insightsCuttingService;
        }

        

        public async Task<ResultViewModel> Handle( GetInsightsByStationCommand request, CancellationToken cancellationToken)
        {


            // montar um serviço que consome a api do insights e traz os dados
            var aiResult = await _insightsCuttingService.BuildPromptInsightService(request.Station, request.StartDate, request.EndDate, request.Question);

            return ResultViewModel<string>.Sucess(aiResult.Data ?? string.Empty, "Insights gerados com sucesso pela IA");
        }
    }
}