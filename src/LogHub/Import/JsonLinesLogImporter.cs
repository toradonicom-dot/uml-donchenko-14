// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using System.Text.Json;
using LogHub.Parsers;

namespace LogHub.Import;

public sealed class JsonLinesLogImporter(Func<TextReader> open) : LogImporter
{
    private static readonly JsonSerializerOptions Options = new() { RespectNullableAnnotations = true };

    protected override TextReader Open() => open();

    protected override string? Read(TextReader source) => source.ReadLine();

    protected override LogEntry Parse(string line)
    {
        try
        {
            var record = JsonSerializer.Deserialize<JsonLogRecord>(line, Options)
                ?? throw new FormatException("Ожидался объект JSON.");
            return new LogEntry { Date = record.Date, Level = record.Level, Message = record.Message };
        }
        catch (JsonException exception)
        {
            throw new FormatException("Некорректная запись JSON Lines.", exception);
        }
    }

    private sealed class JsonLogRecord
    {
        public required DateTime Date { get; init; }
        public required string Level { get; init; }
        public required string Message { get; init; }
    }
}
