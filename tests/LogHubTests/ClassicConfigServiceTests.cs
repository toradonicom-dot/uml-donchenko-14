using LogHub;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace LogHubTests;

[TestCaseOrderer("LogHubTests.ConfigServiceTestOrderer", "LogHubTests")]
public class ClassicConfigServiceTests
{
    private const string Key = "classic-test.profile";

    [Fact]
    public void A_SetsProfile()
    {
        var config = ClassicConfigService.Instance();

        config.SetValue(Key, "file");

        Assert.Equal("file", config.GetValue(Key));
    }

    [Fact(Skip = "Демонстрация: после A_SetsProfile классический синглтон сохраняет общее состояние.")]
    public void B_InitiallyHasNoProfile()
    {
        var config = ClassicConfigService.Instance();

        Assert.Null(config.GetValue(Key));
    }
}

public class ConfigServiceTestOrderer : ITestCaseOrderer
{
    public IEnumerable<TTestCase> OrderTestCases<TTestCase>(
        IEnumerable<TTestCase> testCases)
        where TTestCase : ITestCase
    {
        return testCases.OrderBy(
            testCase => testCase.TestMethod.Method.Name,
            StringComparer.Ordinal);
    }
}