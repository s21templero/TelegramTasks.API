namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record CompleteTaskRequest(Guid task_id, DateTime? time_complete);
}
