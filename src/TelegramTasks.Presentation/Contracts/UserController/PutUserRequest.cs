namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public record PutUserRequest 
    (
        string nickname,
        string firstname,
        string lastname,
        string username,
        Guid botid
    );
}
