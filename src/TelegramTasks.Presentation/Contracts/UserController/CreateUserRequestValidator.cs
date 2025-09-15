using FluentValidation;
using TelegramTasks.API.Presentation.Utils;

namespace TelegramTasks.API.Presentation.Contracts.UserController
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public const int FirstNameMaxLength = 64;
        public const int LastNameMaxLength = 64;
        public const int NicknameMinLength = 3;
        public const int NicknameMaxLength = 50;
        public const int UsernameMinLength = 4;
        public const int UsernameMaxLength = 32;
        public const string EmptyNicknameValidatorMessage = "Nickname is required";
        public const string NicknameLengthValidatorMessage = "Nickname must be between 3 and 50 characters";
        public const string InvalidNicknameValidatorMessage = "Nickname can only contain letters, numbers and underscores";
        public const string FirstnameLengthValidatorMessage = "First name cannot exceed 64 characters";
        public const string InvalidFirstnameValidatorMessage = "First name can only contain letters";
        public const string LastnameLengthValidatorMessage = "Last name cannot exceed 64 characters";
        public const string InvalidLastnameValidatorMessage = "Last name can only contain letters";
        public const string EmptyUsernameValidatorMessage = "Username is required";
        public const string UsernameLengthValidatorMessage = "Username must be between 4 and 32 characters";
        public const string EmptyBotidValidatorMessage = "Botid is required";
        public const string WrongBotidValidatorMessage = "Botid must be a valid GUID v7";
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.nickname)
                .NotEmpty().WithMessage(EmptyNicknameValidatorMessage)
                .Length(NicknameMinLength, NicknameMaxLength).WithMessage(NicknameLengthValidatorMessage)
                .Matches(@"^[a-zA-Z0-9_]+$").WithMessage(InvalidNicknameValidatorMessage);
            RuleFor(x => x.firstname)
                .MaximumLength(FirstNameMaxLength).WithMessage(FirstnameLengthValidatorMessage)
                .Matches(@"^[a-zA-Z]+$").WithMessage(InvalidFirstnameValidatorMessage)
                .When(x => !string.IsNullOrEmpty(x.firstname));
            RuleFor(x => x.lastname)
                .MaximumLength(100).WithMessage(LastnameLengthValidatorMessage)
                .Matches(@"^[a-zA-Z]+$").WithMessage(InvalidLastnameValidatorMessage)
                .When(x => !string.IsNullOrEmpty(x.lastname));
            RuleFor(x => x.username)
                .NotEmpty().WithMessage(EmptyUsernameValidatorMessage)
                .Length(UsernameMinLength, UsernameMaxLength).WithMessage(UsernameLengthValidatorMessage);
            RuleFor(x => x.botid)
                .NotEmpty().WithMessage(EmptyBotidValidatorMessage)
                .Must(ValidateGuid.BeValidGuidV7).WithMessage(WrongBotidValidatorMessage);
        }
    }
}
