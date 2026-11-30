using System.Text.Json;
using LogHub.Parsers;

namespace LogHub.Formatters;

public interface ILogFormatter
{
    string Format(LogEntry entry);
}

public class JsonLogFormatter : ILogFormatter
{
    public string Format(LogEntry entry)
    {
        return JsonSerializer.Serialize(entry);
    }
}