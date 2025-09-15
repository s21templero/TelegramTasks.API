using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using TelegramTasks.API.Presentation.Contracts.UserController;

namespace TelegramTasks.API.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IValidator<CreateUserRequest> _createUserRequestValidator;
        private readonly IValidator<GetUserDataRequest> _getUserDataReqeustValidator;
        private readonly IValidator<PatchUserRequest> _patchUserRequestValidator;
        private readonly IValidator<DeleteUserRequest> _deleteUserRequestValidator;
        public UserController(IValidator<CreateUserRequest> createUserValidator, 
            IValidator<GetUserDataRequest> getUserDataValidator,
            IValidator<PatchUserRequest> patchUserDataValidator,
            IValidator<DeleteUserRequest> deleteUserRequestValidator)
        {
            _createUserRequestValidator = createUserValidator;
            _getUserDataReqeustValidator = getUserDataValidator;
            _patchUserRequestValidator = patchUserDataValidator;
            _deleteUserRequestValidator = deleteUserRequestValidator;
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserDataAsync(GetUserDataRequest request, 
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            var validationResult = await _getUserDataReqeustValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);
            var userId = Guid.Parse(request.user_id);
            return Ok(new GetUserDataResponse(userId.ToString(), "test", "test", "test", "test"));
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateUserAsync([FromBody]CreateUserRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            var validationResult = await _createUserRequestValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
                   return BadRequest(validationResult.Errors);
            throw new NotImplementedException();
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> PutUserDataAsync([FromQuery] Guid userId, 
            PutUserRequest request, 
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            throw new NotImplementedException();
        }
        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> PatchUserDataAsync([FromQuery]PatchUserRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            var validationResult = await _patchUserRequestValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);
            throw new NotImplementedException();
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUserAsync([FromQuery]DeleteUserRequest request,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            var validationResult = await _deleteUserRequestValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);
            throw new NotImplementedException();
        }
    }
}
