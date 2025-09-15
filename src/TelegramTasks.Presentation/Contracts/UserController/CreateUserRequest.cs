namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public record CreateUserRequest
    (
        string nickname,
        string? firstname,
        string? lastname,
        string username,
        Guid botid
    );
}
