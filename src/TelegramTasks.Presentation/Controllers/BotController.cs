using Microsoft.AspNetCore.Mvc;
using TelegramTasks.API.Presentation.Contracts.BotController;

namespace TelegramTasks.API.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BotController : ControllerBase
    {
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetBotDataAsync([FromQuery]Guid id, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateBotAsync([FromBody] CreateUpdateBotRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateBotAsync([FromQuery] Guid id,
            [FromBody] CreateUpdateBotRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPatch("state/{id:guid}")]
        public async Task<IActionResult> SetBotStateAsync([FromQuery] Guid id,
            [FromBody] SetBotStateRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> PatchBotDataAsync([FromQuery] Guid id,
            [FromBody] PatchBotRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteBotAsync([FromQuery] Guid id,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
    }
}
