using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TelegramTasks.API.Presentation.Contracts.UserController;
namespace TelegramTasks.API.PresentationTest.Controllers
{
    public class UserControllerUnit
    {
        private const string TestString = "test";
        [Fact]
        public async Task GetUserData_UnitTest0_ValidGuid()
        {
            // Arrange
            var validator = new GetUserDataRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                validator,
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new GetUserDataRequest(
                Guid.CreateVersion7().ToString()
            );
            // Act
            var result = await controller.GetUserDataAsync(request, CancellationToken.None);
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(new GetUserDataResponse(request.user_id, TestString, TestString, TestString, TestString), okResult.Value);
        }
        [Fact]
        public async Task GetUserData_UnitTest1_EmptyGuid()
        {
            // Arrange
            var validator = new GetUserDataRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                validator,
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new GetUserDataRequest(
                string.Empty
            );
            // Act
            var result = await controller.GetUserDataAsync(request, CancellationToken.None);
            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(GetUserDataRequestValidator.EmptyGuidValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task GetUserData_UnitTest2_WrongVersionGuid()
        {
            // Arrange
            var validator = new GetUserDataRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
               validator,
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new GetUserDataRequest(
                Guid.NewGuid().ToString()
            );
            // Act
            var result = await controller.GetUserDataAsync(request, CancellationToken.None);
            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(GetUserDataRequestValidator.WrongGuidVersionValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task CreateUser_UnitTest0_ValidRequest()
        {
            // Arrange
            var validator = new CreateUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                validator,
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new CreateUserRequest(TestString, TestString, TestString, TestString, Guid.CreateVersion7());
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.CreateUserAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task CreateUser_UnitTest1_EmptyNickname()
        {
            // Arrange
            var validator = new CreateUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                validator,
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new CreateUserRequest(string.Empty, TestString, TestString, TestString, Guid.CreateVersion7());
            // Act & Assert
            var result = await controller.CreateUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(CreateUserRequestValidator.EmptyNicknameValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task CreateUser_UnitTest2_EmptyUsername()
        {
            // Arrange
            var validator = new CreateUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                validator,
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new CreateUserRequest(TestString, TestString, TestString, string.Empty, Guid.CreateVersion7());
            // Act & Assert
            var result = await controller.CreateUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(CreateUserRequestValidator.EmptyUsernameValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task CreateUser_UnitTest3_EmptyGuid()
        {
            // Arrange
            var validator = new CreateUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                validator,
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new CreateUserRequest(TestString, TestString, TestString, TestString, Guid.Empty);
            // Act & Assert
            var result = await controller.CreateUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(CreateUserRequestValidator.EmptyBotidValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task CreateUser_UnitTest4_WrongVersionGuid()
        {
            // Arrange
            var validator = new CreateUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                validator,
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new CreateUserRequest(TestString, TestString, TestString, TestString, Guid.NewGuid());
            // Act & Assert
            var result = await controller.CreateUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(CreateUserRequestValidator.WrongBotidValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task PatchUserData_UnitTest0_ValidRequest()
        {
            // Arrange
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(
                Guid.CreateVersion7().ToString(),
                TestString,
                TestString,
                TestString,
                TestString,
                Guid.CreateVersion7().ToString()
            );
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.PatchUserDataAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task PatchUserData_UnitTest1_InvalidUserid()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(string.Empty, 
                TestString, 
                TestString, 
                TestString,
                TestString, 
                Guid.CreateVersion7().ToString());
            // Act & Assert
            var result = await controller.PatchUserDataAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(PatchUserRequestValidator.EmptyUserIdValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task PatchUserData_UnitTest2_WrongVersionGuid()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.NewGuid().ToString(),
                TestString,
                TestString,
                TestString,
                TestString,
                Guid.CreateVersion7().ToString());
            // Act & Assert
            var result = await controller.PatchUserDataAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(PatchUserRequestValidator.InvalidUserIdValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task PatchUserData_UnitTest3_NullNickName()
        {             
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                null,
                TestString,
                TestString,
                TestString,
                Guid.CreateVersion7().ToString());
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.PatchUserDataAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task PatchUserData_UnitTest4_NullFirstName()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                TestString,
                null,
                TestString,
                TestString,
                Guid.CreateVersion7().ToString());
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.PatchUserDataAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task PatchUserData_UnitTest5_NullLastName()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                TestString,
                TestString,
                null,
                TestString,
                Guid.CreateVersion7().ToString());
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.PatchUserDataAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task PatchUserData_UnitTest6_NullUserName()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                TestString,
                TestString,
                TestString,
                null,
                Guid.CreateVersion7().ToString());
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.PatchUserDataAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task PatchUserData_UnitTest7_NullBotid()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                TestString,
                TestString,
                TestString,
                TestString,
                null);
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.PatchUserDataAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task PatchUserData_UnitTest8_EmptyBotid()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                TestString,
                TestString,
                TestString,
                TestString,
                Guid.Empty.ToString());
            // Act & Assert
            var result = await controller.PatchUserDataAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(CreateUserRequestValidator.WrongBotidValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task PatchUserData_UnitTest8_WrongBotidGuidVersion()
        {
            var validator = new PatchUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                validator,
                Mock.Of<IValidator<DeleteUserRequest>>()
            );
            var request = new PatchUserRequest(Guid.CreateVersion7().ToString(),
                TestString,
                TestString,
                TestString,
                TestString,
                Guid.NewGuid().ToString());
            // Act & Assert
            var result = await controller.PatchUserDataAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(CreateUserRequestValidator.WrongBotidValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task DeleteUser_UnitTest0_ValidRequest()
        {
            // Arrange
            var validator = new DeleteUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                validator
            );
            var request = new DeleteUserRequest(
                Guid.CreateVersion7().ToString()
            );
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() => controller.DeleteUserAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task DeleteUser_UnitTest1_EmptyGuid()
        {             
            // Arrange
            var validator = new DeleteUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                validator
            );
            var request = new DeleteUserRequest(
                string.Empty
            );
            // Act & Assert
            var result = await controller.DeleteUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(DeleteUserRequestValidator.EmptyUserIdValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task DeleteUser_UnitTest2_WrongGuidVersion()
        {
            // Arrange
            var validator = new DeleteUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                validator
            );
            var request = new DeleteUserRequest(
                Guid.NewGuid().ToString()
            );
            // Act & Assert
            var result = await controller.DeleteUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(DeleteUserRequestValidator.InvalidUserIdValidatorMessage, errors[0].ErrorMessage);
        }
        [Fact]
        public async Task DeleteUser_UnitTest2_WrongGuidString()
        {
            // Arrange
            var validator = new DeleteUserRequestValidator();
            var controller = new Presentation.Controllers.UserController(
                Mock.Of<IValidator<CreateUserRequest>>(),
                Mock.Of<IValidator<GetUserDataRequest>>(),
                Mock.Of<IValidator<PatchUserRequest>>(),
                validator
            );
            var request = new DeleteUserRequest(
                TestString
            );
            // Act & Assert
            var result = await controller.DeleteUserAsync(request, CancellationToken.None);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var errors = Assert.IsType<List<ValidationFailure>>(badRequestResult.Value);
            Assert.NotEmpty(errors);
            Assert.Equal(DeleteUserRequestValidator.InvalidUserIdValidatorMessage, errors[0].ErrorMessage);
        }
    }
}
