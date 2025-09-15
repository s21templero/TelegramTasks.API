namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public record PatchUserRequest(string user_id,
        string? nickname,
        string? firstname,
        string? lastname,
        string? username,
        string? botid);
}
