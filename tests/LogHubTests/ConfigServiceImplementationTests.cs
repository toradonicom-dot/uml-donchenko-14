using LogHub;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LogHubTests;

public class ConfigServiceImplementationTests
{
    [Fact]
    public void LazySingletonReturnsSameInstanceAndKeepsValue()
    {
        var first = LazyConfigService.Instance();
        first.SetValue("lazy-test.profile", "console");

        var second = LazyConfigService.Instance();

        Assert.Same(first, second);
        Assert.Equal("console", second.GetValue("lazy-test.profile"));
    }

    [Fact]
    public void ContainerSingletonDoesNotShareStateBetweenProviders()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfigService, ConfigService>();

        using var firstProvider = services.BuildServiceProvider();
        using var secondProvider = services.BuildServiceProvider();

        var first = firstProvider.GetRequiredService<IConfigService>();
        first.SetValue("di-test.profile", "file");

        var same = firstProvider.GetRequiredService<IConfigService>();
        var second = secondProvider.GetRequiredService<IConfigService>();

        Assert.Same(first, same);
        Assert.NotSame(first, second);
        Assert.Equal("file", same.GetValue("di-test.profile"));
        Assert.Null(second.GetValue("di-test.profile"));
    }
}