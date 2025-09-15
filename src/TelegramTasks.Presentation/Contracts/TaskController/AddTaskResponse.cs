namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record AddTaskResponse(Guid task_id, string? error_message = null);
}
