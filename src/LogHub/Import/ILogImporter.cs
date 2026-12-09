// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using LogHub.Parsers;

namespace LogHub.Import;

public interface ILogImporter
{
    ImportResult Import(Action<LogEntry> consume);
}

public readonly record struct ImportResult(int Imported, int Rejected);
