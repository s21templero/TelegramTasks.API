namespace TelegramTasks.API.Presentation.Contracts.BotController
{
    public record CreateUpdateBotRequest(
        string name,
        string version,
        Guid owner_id,
        bool is_active);
}
