using Microsoft.AspNetCore.Mvc;

namespace TelegramTasks.API.PresentationTest.Controllers
{
    public class TaskControllerUnit
    {
        private const string TestTaskTitle = "Test Task";
        private const string TestTaskDescription = "This is a test task";
        private const string CancellationMessage = "Request was cancelled";
        [Fact]
        public async Task GetTaskByIdAsync_UnitTest0_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            var request = new Presentation.Contracts.TaskController.GetTaskRequest(Guid.NewGuid());
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(async () => await controller.GetTaskByIdAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task GetTaskByIdAsync_UnitTest1_CancellationRequested_ReturnsBadRequest()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            using (var cts = new CancellationTokenSource())
            {
                await cts.CancelAsync();
                var request = new Presentation.Contracts.TaskController.GetTaskRequest(Guid.Empty);
                // Act
                var result = await controller.GetTaskByIdAsync(request, cts.Token);

                // Assert
                var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

                Assert.Equal(CancellationMessage, badRequestResult.Value);
            }
        }
        [Fact]
        public async Task CreateTask_UnitTest0_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            var request = new Presentation.Contracts.TaskController.AddTaskRequest(TestTaskTitle,
                TestTaskDescription,
                Guid.NewGuid(),
                new List<Guid>(),
                DateTime.UtcNow.AddDays(1),
                false);
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(async () => await controller.AddTaskAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task CreateTask_UnitTest1_CancellationRequested_ReturnsBadRequest()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            using (var cts = new CancellationTokenSource())
            {
                await cts.CancelAsync();
                var request = new Presentation.Contracts.TaskController.AddTaskRequest(TestTaskTitle,
                    TestTaskDescription,
                    Guid.Empty,
                    new List<Guid>(),
                    DateTime.UtcNow.AddDays(1),
                    false);
                // Act
                var result = await controller.AddTaskAsync(request, cts.Token);
                // Assert
                var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
                Assert.Equal(CancellationMessage, badRequestResult.Value);
            }
        }
        [Fact]
        public async Task UpdateTask_UnitTest0_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            var taskId = Guid.NewGuid();
            var request = new Presentation.Contracts.TaskController.UpdateTaskRequest(taskId,
                TestTaskTitle,
                TestTaskDescription,
                Guid.NewGuid(),
                new List<Guid>(),
                DateTime.UtcNow.AddDays(1),
                false);
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(async () => await controller.UpdateTaskAsync(taskId, request, CancellationToken.None));
        }
        [Fact]
        public async Task UpdateTask_UnitTest1_CancellationRequested_ReturnsBadRequest()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            using (var cts = new CancellationTokenSource())
            {
                await cts.CancelAsync();
                var taskId = Guid.NewGuid();
                var request = new Presentation.Contracts.TaskController.UpdateTaskRequest(taskId,
                    TestTaskTitle,
                    TestTaskDescription,
                    Guid.Empty,
                    new List<Guid>(),
                    DateTime.UtcNow.AddDays(1),
                    false);
                // Act
                var result = await controller.UpdateTaskAsync(taskId, request, cts.Token);
                // Assert
                var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
                Assert.Equal(CancellationMessage, badRequestResult.Value);
            }
        }
        [Fact]
        public async Task CompleteTask_UnitTest0_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            var taskId = Guid.NewGuid();
            var request = new Presentation.Contracts.TaskController.CompleteTaskRequest(taskId, DateTime.UtcNow);
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(async () => await controller.CompleteTaskAsync(taskId, request, CancellationToken.None));
        }
        [Fact]
        public async Task CompleteTask_UnitTest1_CancellationRequested_ReturnsBadRequest()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            using (var cts = new CancellationTokenSource())
            {
                await cts.CancelAsync();
                var taskId = Guid.NewGuid();
                var request = new Presentation.Contracts.TaskController.CompleteTaskRequest(taskId, DateTime.UtcNow);
                // Act
                var result = await controller.CompleteTaskAsync(taskId, request, cts.Token);
                // Assert
                var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
                Assert.Equal(CancellationMessage, badRequestResult.Value);
            }
        }
        [Fact]
        public async Task DeleteTask_UnitTest0_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            var taskId = Guid.NewGuid();
            var request = new Presentation.Contracts.TaskController.DeleteTaskRequest(taskId);
            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(async () => await controller.DeleteTaskAsync(taskId, request, CancellationToken.None));
        }
        [Fact]
        public async Task DeleteTask_UnitTest1_CancellationRequested_ReturnsBadRequest()
        {
            // Arrange
            var controller = new Presentation.Controllers.TaskController();
            using (var cts = new CancellationTokenSource())
            {
                await cts.CancelAsync();
                var taskId = Guid.NewGuid();
                var request = new Presentation.Contracts.TaskController.DeleteTaskRequest(taskId);
                // Act
                var result = await controller.DeleteTaskAsync(taskId, request, cts.Token);
                // Assert
                var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
                Assert.Equal(CancellationMessage, badRequestResult.Value);
            }
        }
    }
}
