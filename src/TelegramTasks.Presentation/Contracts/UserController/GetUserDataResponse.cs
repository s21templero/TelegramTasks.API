namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public record GetUserDataResponse
    ( 
        string user_id,
        string username,
        string first_name,
        string last_name,
        string telegram
    );
}
