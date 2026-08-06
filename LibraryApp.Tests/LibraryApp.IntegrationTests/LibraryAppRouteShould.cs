using System.Net;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LibraryApp.IntegrationTests
{
    public class LibraryAppRouteShould : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public LibraryAppRouteShould(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Home")]
        [InlineData("/Home/Privacy")]
        [InlineData("/Books")] // Requires DB access
        [InlineData("/Books/Details/1")] // Requires Seeded Data (Book ID 1)
        [InlineData("/Authors")]
        [InlineData("/LibraryBranches")]
        public async Task CheckPageStatus(string url)
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync(url);

            // Assert
            // 1. Verify we get a 200 OK
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // 2. Verify we got HTML back
            Assert.NotNull(response.Content.Headers.ContentType); // Fixes CS8602 warning
            Assert.Equal("text/html; charset=utf-8",
                response.Content.Headers.ContentType.ToString());
        }
    }
}