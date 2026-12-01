using learn_cicd.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace learn_cicd.Tests
{
    public class ValuesControllerTests
    {
        [Fact]
        public void GetResult_ReturnsOkWithDefaultItems()
        {
            var controller = new ValuesController();

            var result = controller.getResutl();

            var ok = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<List<string>>(ok.Value);
            Assert.Equal(new[] { "a", "b" }, items);
        }

        [Fact]
        public void Post_AddsCdToTheList()
        {
            var controller = new ValuesController();
            var input = new List<string> { "x" };

            var result = controller.post(input);

            var ok = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<List<string>>(ok.Value);
            Assert.Equal(new[] { "x", "cd" }, items);
        }
    }
}
