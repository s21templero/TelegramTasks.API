using Microsoft.AspNetCore.Mvc;
using System.Threading;
using TelegramTasks.API.Presentation.Contracts.TaskController;

namespace TelegramTasks.API.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTaskByIdAsync([FromQuery] GetTaskRequest request, 
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddTaskAsync([FromBody] AddTaskRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateTaskAsync([FromQuery] Guid id, [FromBody] UpdateTaskRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            if (!id.Equals(request.id))
                return BadRequest("Task ID in query does not match Task ID in body");
            throw new NotImplementedException();
        }
        [HttpPatch("complete/{id:guid}")]
        public async Task<IActionResult> CompleteTaskAsync([FromQuery] Guid id, [FromBody] CompleteTaskRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            if (!id.Equals(request.task_id))
                return BadRequest("Task ID in query does not match Task ID in body");
            throw new NotImplementedException();
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteTaskAsync([FromQuery] Guid id, [FromBody] DeleteTaskRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            if (!id.Equals(request.id))
                return BadRequest("Task ID in query does not match Task ID in body");
            throw new NotImplementedException();
        }
    }
}
