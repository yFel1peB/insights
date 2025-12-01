using MediatR;
using Microsoft.AspNetCore.Mvc;
using Stara.InsightsPlatform.Application.Commands.Insights;

namespace Stara.InsightsPlatform.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptGenerationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PromptGenerationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("[action]")]
        
        public async Task<IActionResult> Generate([FromBody] PromptGenerationCommand command)
        {
            var result = await _mediator.Send(command);
            
            return Ok(result);
        }
    }
}
