using MediatR;
using Microsoft.AspNetCore.Mvc;
using Stara.InsightsPlatform.Application.Commands.Insights;
using Stara.InsightsPlatform.Application.Models.Result;
using Swashbuckle.AspNetCore.Annotations;

namespace Stara.InsightsPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsightsActionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public InsightsActionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Obtém os insights de uma estação específica.
        /// </summary>
        /// <param name="command">Filtros para buscar insights por estação</param>
        /// <returns>Retorna os insights encontrados ou mensagem de erro</returns>
        [HttpGet("[action]")]
        [SwaggerOperation(
        Summary = "Busca insights por estação ",
        Description = "Retorna os insights disponíveis para uma estação específica informada no parâmetro."
    )]
        [ProducesResponseType(typeof(ResultViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ResultViewModel> GetInsightByStation([FromQuery] GetInsightsByStationCommand command)
        {
            var insights = await _mediator.Send(command);

            if (insights != null)
                return insights;
            else
                return ResultViewModel.Error($"Insight não encontrado", 404);
        }

    }
}