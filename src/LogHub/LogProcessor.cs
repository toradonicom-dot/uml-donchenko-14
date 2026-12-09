using LogHub.Filter;
using LogHub.Formatters;
using LogHub.Import;
using LogHub.Parsers;
using LogHub.Writers;

namespace LogHub;

public class LogProcessor
{
    private readonly ILogParser _parser;
    private readonly ILogFilter _filter;
    private readonly ILogFormatter _formatter;
    private readonly ILogWriter _writer;

    public LogProcessor(ILogParser parser, ILogFilter filter, ILogFormatter formatter, ILogWriter writer)
    {
        _parser = parser;
        _filter = filter;
        _formatter = formatter;
        _writer = writer;
    }

    // Импорт через стратегию подготовлен с ChatGPT (https://chatgpt.com/).
    public ImportResult Process(ILogImporter importer) => importer.Import(ProcessEntry);

    public void ProcessLine(string line) => ProcessEntry(_parser.Parse(line));

    private void ProcessEntry(LogEntry entry)
    {
        if (_filter.IsMatch(entry))
        {
            var formatted = _formatter.Format(entry);
            _writer.Write(formatted);
        }
    }
}
