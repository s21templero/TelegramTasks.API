namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record CompleteTaskResponse(Guid task_id, DateTime time_complete, string? error_message);
}
