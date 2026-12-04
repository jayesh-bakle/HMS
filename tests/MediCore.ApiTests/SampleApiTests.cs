using MediCore.Api;
using Xunit;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MediCore.Api.Tests
{
    public class SampleApiTests
    {
        [Fact]
        public async Task Test1_AssertTrue()
        {
            Assert.True(true);
        }

        [Fact]
        public async Task Test2_CheckControllerExists()
        {
            // Arrange
            var controllerName = "AuthController";
            
            // Act & Assert
            Assert.Contains("AuthController", typeof(AuthController).Name);
        }
    }
}
