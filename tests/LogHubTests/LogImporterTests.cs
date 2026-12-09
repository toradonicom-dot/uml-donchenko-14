// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using LogHub;
using LogHub.Filter;
using LogHub.Formatters;
using LogHub.Import;
using LogHub.Parsers;
using LogHub.Writers;

namespace LogHubTests;

public sealed class LogImporterTests
{
    private const string FixedWidthLine = "2026-11-29 10:00:00 INFO  Событие";
    private const string JsonLine = """
        {"Date":"2026-11-29T10:00:00","Level":"INFO","Message":"Из JSON"}
        """;

    [Fact]
    public void StrategyCanBeSwappedOnTheSameProcessor()
    {
        var writer = new RecordingWriter();
        var parser = new FixedWidthLogParser(19, 5);
        var processor = new LogProcessor(parser, new LevelLogFilter("INFO"), new JsonLogFormatter(), writer);

        processor.Process(new InMemoryLogImporter(FixedWidthLine, parser));
        processor.Process(new JsonLinesLogImporter(() => new StringReader(JsonLine)));

        Assert.Collection(writer.Messages,
            message => Assert.Equal("Событие", ReadMessage(message)),
            message => Assert.Equal("Из JSON", ReadMessage(message)));
    }

    [Fact]
    public void TemplateCallsTheStepsInOrder()
    {
        var mock = new RecordingImporter();
        var result = mock.Import(_ => mock.Calls.Add("consume"));

        Assert.Equal(new ImportResult(1, 0), result);
        Assert.Equal(new[] { "open", "read", "parse", "validate", "consume", "read", "close", "dispose" }, mock.Calls);
    }

    [Fact]
    public void TemplateClosesAndDisposesWhenTheConsumerThrows()
    {
        var mock = new RecordingImporter();

        Assert.Throws<InvalidOperationException>(() => mock.Import(_ => throw new InvalidOperationException()));

        Assert.Equal(new[] { "open", "read", "parse", "validate", "close", "dispose" }, mock.Calls);
    }

    [Fact]
    public void DefaultHookAcceptsInMemoryRecordWithAnEmptyMessage()
    {
        var importer = new InMemoryLogImporter("2026-11-29 10:00:00 INFO  ", new FixedWidthLogParser(19, 5));
        var entries = new List<LogEntry>();

        Assert.Equal(new ImportResult(1, 0), importer.Import(entries.Add));
        Assert.Empty(Assert.Single(entries).Message);
    }

    [Fact]
    public void OverriddenHookRejectsParsedRecordWithAnEmptyMessage()
    {
        var entries = new List<LogEntry>();
        var importer = FixedWidth($"2026-11-29 10:00:00 INFO  \n{FixedWidthLine}");

        Assert.Equal(new ImportResult(1, 1), importer.Import(entries.Add));
        Assert.Equal("Событие", Assert.Single(entries).Message);
    }

    [Fact]
    public void FixedWidthImporterUsesTheConfiguredColumnWidths()
    {
        var importer = FixedWidth("2026-11-29 10:00:00   WARNING Схема из конфигурации", 21, 7);
        var entries = new List<LogEntry>();

        Assert.Equal(new ImportResult(1, 0), importer.Import(entries.Add));
        Assert.Equal("WARNING", Assert.Single(entries).Level);
    }

    [Fact]
    public void FixedWidthImporterSkipsShortAndInvalidDateLines()
    {
        var entries = new List<LogEntry>();
        var importer = FixedWidth($"короткая строка\n2026-02-31 10:00:00 INFO  Некорректная дата\n{FixedWidthLine}");

        Assert.Equal(new ImportResult(1, 2), importer.Import(entries.Add));
        Assert.Equal(new DateTime(2026, 11, 29, 10, 0, 0), Assert.Single(entries).Date);
    }

    [Fact]
    public void JsonLinesImporterSkipsSyntaxErrorsNullAndMissingFields()
    {
        var importer = new JsonLinesLogImporter(() => new StringReader($"{{\nnull\n{{\"Level\":\"INFO\"}}\n{JsonLine}"));
        var entries = new List<LogEntry>();

        Assert.Equal(new ImportResult(1, 3), importer.Import(entries.Add));
        Assert.Equal("Из JSON", Assert.Single(entries).Message);
    }

    [Fact]
    public void EmptySourceDoesNotDeliverRecords()
    {
        var importer = new InMemoryLogImporter(string.Empty, new FixedWidthLogParser(19, 5));
        var entries = new List<LogEntry>();

        Assert.Equal(new ImportResult(0, 0), importer.Import(entries.Add));
        Assert.Empty(entries);
    }

    [Fact]
    public void InMemoryImporterOpensANewReaderOnEveryCall()
    {
        var importer = new InMemoryLogImporter(FixedWidthLine, new FixedWidthLogParser(19, 5));
        var first = new List<LogEntry>();
        var second = new List<LogEntry>();

        Assert.Equal(importer.Import(first.Add), importer.Import(second.Add));
        Assert.Equal(Assert.Single(first).Message, Assert.Single(second).Message);
    }

    [Fact]
    public void ImportRunsTheExistingFilterBeforeWriting()
    {
        var parser = new FixedWidthLogParser(19, 5);
        var writer = new RecordingWriter();
        var processor = new LogProcessor(parser, new LevelLogFilter("INFO"), new JsonLogFormatter(), writer);
        var importer = new InMemoryLogImporter($"{FixedWidthLine}\n2026-11-29 10:05:00 DEBUG Отфильтровать", parser);

        Assert.Equal(new ImportResult(2, 0), processor.Process(importer));
        Assert.Equal("Событие", ReadMessage(Assert.Single(writer.Messages)));
    }

    private static FixedWidthLogImporter FixedWidth(string text, int dateWidth = 19, int levelWidth = 5) =>
        new(() => new StringReader(text), new FixedWidthLogParser(dateWidth, levelWidth));

    private static string? ReadMessage(string json)
    {
        using var document = System.Text.Json.JsonDocument.Parse(json);
        return document.RootElement.GetProperty("Message").GetString();
    }

    private sealed class RecordingWriter : ILogWriter
    {
        public List<string> Messages { get; } = new();
        public void Write(string message) => Messages.Add(message);
    }

    private sealed class RecordingImporter : LogImporter
    {
        public List<string> Calls { get; } = new();

        protected override TextReader Open()
        {
            Calls.Add("open");
            return new RecordingReader(Calls);
        }

        protected override string? Read(TextReader source)
        {
            Calls.Add("read");
            return source.ReadLine();
        }

        protected override LogEntry Parse(string line)
        {
            Calls.Add("parse");
            return new LogEntry { Message = line };
        }

        protected override bool Validate(LogEntry entry)
        {
            Calls.Add("validate");
            return base.Validate(entry);
        }
    }

    private sealed class RecordingReader(List<string> calls) : StringReader("record")
    {
        public override void Close() => calls.Add("close");

        protected override void Dispose(bool disposing)
        {
            calls.Add("dispose");
            base.Dispose(disposing);
        }
    }
}
