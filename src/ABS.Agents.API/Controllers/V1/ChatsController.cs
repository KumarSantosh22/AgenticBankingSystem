using ABS.Agents.Application.Interfaces.API.V1;
using ABS.Core.Models.Agents;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ABS.Agents.API.Controllers.V1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ChatsController : ControllerBase
    {
        private readonly IChatsFacade _chatsFacade;

        public ChatsController(IChatsFacade chatsFacade)
        {
            _chatsFacade = chatsFacade;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ChatRequest request)
        {
            var response = await _chatsFacade.AskAsync(request);
            return Ok(response);    
        }
    }
}
