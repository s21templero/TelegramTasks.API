using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TelegramTasks.API.Presentation.Contracts.MetaController;

namespace TelegramTasks.API.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetaController : ControllerBase
    {
        public const string BotIdentifierConfigKey = "BotIdentifier";
        public const string BotNameConfigKey = "BotName";
        public const string BotApiVersionConfigKey = "SupportedApiVersions";
        public const string BotEndpointMapConfigKey = "BotEndpointMap";
        public const string DefaultBotIdentifier = "unregistered";
        public const string DefaultBotName = "UnnamedBot";
        public const string DefaultBotEndpointMap = "ErrNotSet";

        private readonly string _botIdentifier;
        private readonly string _botName;
        private readonly string _botEndpointMap;
        private readonly List<string> _supportedVersions = new List<string>();
        public MetaController(IConfiguration configuration)
        {
            var botIdentifierFromConfig = configuration.GetValue<string>(BotIdentifierConfigKey);
            _botIdentifier = !string.IsNullOrEmpty(botIdentifierFromConfig) ? 
                botIdentifierFromConfig : DefaultBotIdentifier;
            var botNameFromConfig = configuration.GetValue<string>(BotNameConfigKey);
            _botName = !string.IsNullOrEmpty(botNameFromConfig) ? 
                botNameFromConfig : DefaultBotName;
            var supportedVersionsFromConfig = configuration.GetSection(BotApiVersionConfigKey).Get<List<string>>();
            if (supportedVersionsFromConfig is not null && supportedVersionsFromConfig.Any())
                _supportedVersions = supportedVersionsFromConfig;
            var botEndpointMapFromConfig = configuration.GetValue<string>(BotEndpointMapConfigKey);
            _botEndpointMap = !string.IsNullOrEmpty(botEndpointMapFromConfig) ?
                botEndpointMapFromConfig : DefaultBotEndpointMap;
        }
        [HttpGet("version")]
        public async Task<IActionResult> GetApiMetaInformationAsync(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return BadRequest("Request was cancelled");
            return Ok(new GetApiMetaInformationResult(_botIdentifier, 
                _botName, 
                _supportedVersions.Any() ? _supportedVersions[0] : string.Empty, 
                _supportedVersions,
                _botEndpointMap));
        }
    }
}
