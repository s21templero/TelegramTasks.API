namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record DeleteTaskResponse(bool is_deleted, DateTime delete_at, string? error_message = null);
}
