using MediatR;
using System.Text.Encodings.Web;
using System.Text.Json;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetVariablesCommandHandler : IRequestHandler<GetVariablesCommand, ResultViewModel>
    {

        private readonly IGetVariablesService _service;

        public GetVariablesCommandHandler(IGetVariablesService service)
        {
            _service = service;
        }

        public async Task<ResultViewModel> Handle(GetVariablesCommand request, CancellationToken cancellationToken)
        {
            var result = await _service.SaveAsyncVariables(
                request.Pergunta,
                request.StartDate,
                request.EndDate,
                request.Maquina,
                request.Errors
            );

            return result;
        }
    }
}
