using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using TelegramTasks.API.Presentation.Controllers;

namespace TelegramTasks.API.PresentationTest.Controllers
{
    public class MetaControllerUnit
    {
        public const string TestBotIdentifier = "1109251719test";
        public const string TestBotName = "TelegramTasksTestBot";
        public const string TestSupportedVersion1 = "1.0.0";
        public const string TestSupportedVersion2 = "0.9.0";
        public const string TestEndpointMap = "https://telegramtasksbot.test/api";
        [Fact]
        public async Task GetApiMetaInformation_UnitTest0_ValidConfig()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { MetaController.BotIdentifierConfigKey, TestBotIdentifier },
                    { MetaController.BotNameConfigKey, TestBotName },
                    { $"{MetaController.BotApiVersionConfigKey}:0", TestSupportedVersion1 },
                    { $"{MetaController.BotApiVersionConfigKey}:1", TestSupportedVersion2 },
                    { MetaController.BotEndpointMapConfigKey, TestEndpointMap }
                })
                .Build();
            // Arrange
            var controller = new MetaController(configuration);
            // Act
            var result = await controller.GetApiMetaInformationAsync(CancellationToken.None);
            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var returnValue = Assert.IsType<TelegramTasks.API.Presentation.Contracts.MetaController.GetApiMetaInformationResult>(okResult.Value);
            Assert.Equal(TestBotIdentifier, returnValue.bot_identifier);
            Assert.Equal(TestBotName, returnValue.bot_name);
            Assert.Equal(TestSupportedVersion1, returnValue.api_version);
            Assert.Contains(TestSupportedVersion1, returnValue.api_supported);
            Assert.Contains(TestSupportedVersion2, returnValue.api_supported);
            Assert.Equal(TestEndpointMap, returnValue.endpoint_map);
        }
        [Fact]
        public async Task GetApiMetaInformation_UnitTest1_NoConfig()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>())
                .Build();
            // Arrange
            var controller = new MetaController(configuration);
            // Act
            var result = await controller.GetApiMetaInformationAsync(CancellationToken.None);
            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var returnValue = Assert.IsType<Presentation.Contracts.MetaController.GetApiMetaInformationResult>(okResult.Value);
            Assert.Equal(MetaController.DefaultBotIdentifier, returnValue.bot_identifier);
            Assert.Equal(MetaController.DefaultBotName, returnValue.bot_name);
            Assert.Equal(string.Empty, returnValue.api_version);
            Assert.True(!returnValue.api_supported.Any());
            Assert.Equal(MetaController.DefaultBotEndpointMap, returnValue.endpoint_map);
        }
    }
}
