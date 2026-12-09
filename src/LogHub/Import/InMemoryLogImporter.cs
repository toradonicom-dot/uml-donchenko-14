// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using LogHub.Parsers;

namespace LogHub.Import;

public sealed class InMemoryLogImporter(string text, ILogParser parser) : LogImporter
{
    protected override TextReader Open() => new StringReader(text);

    protected override string? Read(TextReader source) => source.ReadLine();

    protected override LogEntry Parse(string line) => parser.Parse(line);
}
