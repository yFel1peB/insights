using MediatR;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetVariablesCommandHandler : IRequestHandler<GetVariablesCommand, ResultViewModel>
    {
        private readonly IGetVariablesService _service;
        private readonly IMediator _mediator;

        public GetVariablesCommandHandler(IGetVariablesService service, IMediator mediator)
        {
            _service = service;
            _mediator = mediator;
        }

        public async Task<ResultViewModel> Handle(GetVariablesCommand request, CancellationToken cancellationToken)
        {
         
            var saveResult = await _service.SaveAsyncVariables(
                request.Pergunta,
                request.Maquina,
                request.Errors,
                request.EndDate,
                request.StartDate
            );

            if (!saveResult.IsSucess)
                return saveResult;

            // { changed code } — disparar automaticamente o PromptGenerationCommand
            var promptCommand = new PromptGenerationCommand
            {
                Pergunta = request.Pergunta,
                Maquina = request.Maquina,
                Logs = saveResult.Data ?? string.Empty, // JSON dos errors salvo
                Top_K = 5
            };

            var aiResult = await _mediator.Send(promptCommand, cancellationToken);

            // Retorna a resposta da IA diretamente para o front
            return aiResult;
        }
    }
}
