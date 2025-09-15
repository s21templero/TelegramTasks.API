namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record UpdateTaskRequest(Guid id,
        string? title,
        string? description,
        Guid? parent_id = null,
        List<Guid>? children_ids = null,
        DateTime? due_date = null,
        bool? is_completed = false);
}
