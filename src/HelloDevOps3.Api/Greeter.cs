// under root directory: src/HelloDevOps3.Api

namespace HelloDevOps3.Api;

public static class Greeter
{
    public static string Greet(string name) =>
        string.IsNullOrWhiteSpace(name) ? "Hello, stranger!" : $"Hello, {name}!";
}