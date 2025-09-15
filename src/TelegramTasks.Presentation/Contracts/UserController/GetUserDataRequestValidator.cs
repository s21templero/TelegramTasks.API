using FluentValidation;
using TelegramTasks.API.Presentation.Utils;

namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public class GetUserDataRequestValidator : AbstractValidator<GetUserDataRequest>
    {
        public const string WrongGuidVersionValidatorMessage = "User ID must be a valid GUID version 7";
        public const string EmptyGuidValidatorMessage = "User ID is required";
        public GetUserDataRequestValidator()
        {
            RuleFor(x => x.user_id)
                .NotEmpty().WithMessage(EmptyGuidValidatorMessage)
                .Must(ValidateGuid.BeValidGuidV7).WithMessage(WrongGuidVersionValidatorMessage);
        }
    }
}
