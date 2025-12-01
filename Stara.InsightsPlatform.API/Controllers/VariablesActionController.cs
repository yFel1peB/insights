using MediatR;
using Microsoft.AspNetCore.Mvc;
using Stara.InsightsPlatform.Application.Commands.Insights;
using Stara.InsightsPlatform.Application.Models.Result;
using Swashbuckle.AspNetCore.Annotations;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Cors;

//Retorna as variaveis do front end.
namespace Stara.InsightsPlatform.API.Controllers
{
    [EnableCors("CorsPolicy")]
    [ApiController]
    [Route("api/[controller]")]
    public class VariablesActionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public VariablesActionController(IMediator mediator)
        {
            _mediator = mediator;
        }
        

        [HttpPost("[action]")]
        [SwaggerOperation(
        Description = "Retorna as variaveis do front end.")]

        [ProducesResponseType(typeof(ResultViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<ResultViewModel> GetVariables([FromBody] GetVariablesCommand command)
        {

 
            var result = await _mediator.Send(command);

            return result ?? ResultViewModel.Error("variables não encontradas", 404);
        }
    }
}