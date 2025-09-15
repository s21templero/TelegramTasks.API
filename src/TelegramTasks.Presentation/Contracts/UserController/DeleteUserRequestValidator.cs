using FluentValidation;
using TelegramTasks.API.Presentation.Utils;

namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public class DeleteUserRequestValidator : AbstractValidator<DeleteUserRequest>
    {
        public const string EmptyUserIdValidatorMessage = "User ID is required";
        public const string InvalidUserIdValidatorMessage = "User ID must be a valid GUID version 7";
        public DeleteUserRequestValidator()
        {
            RuleFor(x => x.user_id)
                .NotEmpty().WithMessage(EmptyUserIdValidatorMessage)
                .Must(ValidateGuid.BeValidGuidV7).WithMessage(InvalidUserIdValidatorMessage);
        }
    }
}
