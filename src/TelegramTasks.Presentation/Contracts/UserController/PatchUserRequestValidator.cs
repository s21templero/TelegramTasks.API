using FluentValidation;
using TelegramTasks.API.Presentation.Utils;

namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public class PatchUserRequestValidator : AbstractValidator<PatchUserRequest>
    {
        public const string EmptyUserIdValidatorMessage = "User ID is required";
        public const string InvalidUserIdValidatorMessage = "User ID must be a valid GUID version 7";
        public PatchUserRequestValidator() {
            RuleFor(x => x.user_id)
                .NotEmpty()
                    .WithMessage(EmptyUserIdValidatorMessage)
                .Must(ValidateGuid.BeValidGuidV7)
                    .WithMessage(InvalidUserIdValidatorMessage);
            RuleFor(x => x.nickname)
                .Length(CreateUserRequestValidator.NicknameMinLength, 
                    CreateUserRequestValidator.NicknameMaxLength)
                    .WithMessage(CreateUserRequestValidator.NicknameLengthValidatorMessage)
                .Matches(@"^[a-zA-Z0-9_]+$")
                    .WithMessage(CreateUserRequestValidator.InvalidNicknameValidatorMessage);
            RuleFor(x => x.firstname)
                .MaximumLength(CreateUserRequestValidator.FirstNameMaxLength)
                    .WithMessage(CreateUserRequestValidator.FirstnameLengthValidatorMessage)
                .Matches(@"^[a-zA-Z]+$")
                    .WithMessage(CreateUserRequestValidator.InvalidFirstnameValidatorMessage)
                .When(x => !string.IsNullOrEmpty(x.firstname));
            RuleFor(x => x.lastname)
                .MaximumLength(100)
                    .WithMessage(CreateUserRequestValidator.LastnameLengthValidatorMessage)
                .Matches(@"^[a-zA-Z]+$")
                    .WithMessage(CreateUserRequestValidator.InvalidLastnameValidatorMessage)
                .When(x => !string.IsNullOrEmpty(x.lastname));
            RuleFor(x => x.username)
                .Length(CreateUserRequestValidator.UsernameMinLength, 
                    CreateUserRequestValidator.UsernameMaxLength)
                    .WithMessage(CreateUserRequestValidator.UsernameLengthValidatorMessage);
            RuleFor(x => x.botid)
                .Must(ValidateGuid.BeValidGuidV7OrNull)
                    .WithMessage(CreateUserRequestValidator.WrongBotidValidatorMessage);
        }
    }
}
