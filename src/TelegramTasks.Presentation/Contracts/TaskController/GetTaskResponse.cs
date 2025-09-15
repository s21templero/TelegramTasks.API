namespace TelegramTasks.API.Presentation.Contracts.TaskController
{
    public record GetTaskResponse(Guid id, 
        string title, 
        string description, 
        bool is_completed, 
        Guid parent, 
        List<Guid> children);
}
