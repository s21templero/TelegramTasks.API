namespace TelegramTasks.API.Presentation.Contracts.BotController
{
    public record PatchBotRequest(string? name,
        string? version,
        Guid? owner_id,
        bool? is_active);
}
