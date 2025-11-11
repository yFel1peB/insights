using MediatR;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class PromptGenerationCommandHandler : IRequestHandler<PromptGenerationCommand, ResultViewModel>
    {
        private readonly IPromptGeneration _promptGeneration;

        public PromptGenerationCommandHandler(IPromptGeneration promptGeneration)
        {
            _promptGeneration = promptGeneration;
        }

        public async Task<ResultViewModel> Handle(PromptGenerationCommand request, CancellationToken cancellationToken)
        {
            var aiResult = await _promptGeneration.BuildPromptGeneration(
                 request.Pergunta, request.Maquina, request.Logs, request.Top_K);

            Console.WriteLine(aiResult);

            if (!aiResult.Success)
                return ResultViewModel.Error(aiResult.Data ?? "Erro ao gerar insights", 500);

            return ResultViewModel<string>.Sucess(aiResult.Data ?? string.Empty, "Insights gerados com sucesso pelo Prompt Generation");
        }
    }
}
