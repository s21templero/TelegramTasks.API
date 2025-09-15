namespace TelegramTasks.API.Presentation.Contracts.BotController
{
    public record SetBotStateResponse(bool is_changed, string error_message);
}
