using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
namespace learn_cicd.Tests
{
    public class ValuesApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ValuesApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }
        [Fact]
        public async Task Get_Char_ReturnsDefaultItems()
        {
            var response = await _client.GetAsync("/api/values/char");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var items = await response.Content.ReadFromJsonAsync<List<string>>();
            Assert.Equal(new[] { "a", "b" }, items);
        }

        [Fact]
        public async Task Post_AddsCdAndReturnsList()
        {
            var response = await _client.PostAsJsonAsync("/api/values", new[] { "x", "y" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var items = await response.Content.ReadFromJsonAsync<List<string>>();
            Assert.Equal(new[] { "x", "y", "cd" }, items);
        }
    }
}
