namespace TelegramTasks.API.Presentation.Contracts.MetaController
{
    public record GetApiMetaInformationResult(string bot_identifier, 
        string bot_name, 
        string api_version, 
        List<string> api_supported,
        string endpoint_map);
}
