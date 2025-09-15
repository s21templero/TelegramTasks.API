namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record UpdateTaskResponse(Guid task_id, string? error_message = null);
}
