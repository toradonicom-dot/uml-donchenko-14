// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using LogHub.Parsers;

namespace LogHub.Import;

public sealed class FixedWidthLogImporter(Func<TextReader> open, FixedWidthLogParser parser) : LogImporter
{
    protected override TextReader Open() => open();

    protected override string? Read(TextReader source) => source.ReadLine();

    protected override LogEntry Parse(string line) => parser.Parse(line);

    protected override bool Validate(LogEntry entry) =>
        !string.IsNullOrWhiteSpace(entry.Level) && !string.IsNullOrWhiteSpace(entry.Message);
}
