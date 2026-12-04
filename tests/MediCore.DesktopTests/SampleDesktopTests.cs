using MediCore.Desktop;
using Xunit;

namespace MediCore.Desktop.Tests
{
    public class SampleDesktopTests
    {
        [Fact]
        public void Test1_ViewModel_Property_Can_Set()
        {
            // Arrange
            var viewModel = new MainViewModel();
            
            // Act
            viewModel.Title = "Test Title";
            
            // Assert
            Assert.Equal("Test Title", viewModel.Title);
        }
    }
}
