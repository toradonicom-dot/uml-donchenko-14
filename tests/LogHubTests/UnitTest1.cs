using LogHub;
using LogHub.Filter;
using LogHub.Formatters;
using LogHub.Parsers;
using LogHub.Writers;
using Xunit;

namespace LogHubTests;

public class LogProcessorTests
{
    [Fact]
    public void Parser_ShouldParseValidLine()
    {
        var parser = new SimpleLogParser();
        var entry = parser.Parse("2026-11-29 10:00:00 INFO Message");
        Assert.Equal("INFO", entry.Level);
        Assert.Equal("Message", entry.Message);
    }

    [Fact]
    public void Parser_ShouldHandleInvalidLine()
    {
        var parser = new SimpleLogParser();
        var entry = parser.Parse("InvalidLine");
        Assert.NotNull(entry);
    }

    [Fact]
    public void Filter_ShouldBlockDebug()
    {
        var filter = new LevelLogFilter("INFO");
        var entry = new LogEntry { Level = "DEBUG" };
        Assert.False(filter.IsMatch(entry));
    }

    [Fact]
    public void Filter_ShouldAllowInfo()
    {
        var filter = new LevelLogFilter("INFO");
        var entry = new LogEntry { Level = "INFO" };
        Assert.True(filter.IsMatch(entry));
    }

    [Fact]
    public void Formatter_ShouldReturnJson()
    {
        var formatter = new JsonLogFormatter();
        var entry = new LogEntry { Level = "INFO", Message = "Test" };
        var result = formatter.Format(entry);
        Assert.Contains("\"Level\":\"INFO\"", result);
    }

    [Fact]
    public void Processor_ShouldCallWriter_WhenFilterPasses()
    {
        var mockWriter = new MockWriter();
        var processor = new LogProcessor(
            new SimpleLogParser(),
            new LevelLogFilter("INFO"),
            new JsonLogFormatter(),
            mockWriter
        );

        processor.ProcessLine("2026-11-29 10:00:00 INFO Message");
        
        Assert.Equal(1, mockWriter.WriteCount);
    }
}

public class MockWriter : ILogWriter
{
    public int WriteCount { get; private set; }
    public void Write(string message) => WriteCount++;
}
