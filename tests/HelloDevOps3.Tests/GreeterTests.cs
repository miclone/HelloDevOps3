// under root directory: tests/HelloDevOps3.Tests

using HelloDevOps3.Api;
using Xunit;

namespace HelloDevOps3.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_WithName_ReturnsGreeting()
    {
        Assert.Equal("Hello, Michael!", Greeter.Greet("Michael"));
    }

    [Fact]
    public void Greet_Empty_ReturnsStranger()
    {
        Assert.Equal("Hello, stranger!", Greeter.Greet(""));
    }
}