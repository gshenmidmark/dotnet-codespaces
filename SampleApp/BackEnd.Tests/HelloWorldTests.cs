using Xunit;

public class HelloWorldTests
{
    [Fact]
    public void TestHelloWorld()
    {
        Assert.Equal("Hello, World!", GetHelloWorld());
    }

    private string GetHelloWorld()
    {
        return "Hello, World!";
    }
}