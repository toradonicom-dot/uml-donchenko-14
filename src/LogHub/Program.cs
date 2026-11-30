using LogHub;
using LogHub.Filter;
using LogHub.Formatters;
using LogHub.Parsers;
using LogHub.Writers;

var parser = new SimpleLogParser();
var filter = new LevelLogFilter("INFO");
var formatter = new JsonLogFormatter();
var writer = new TelegramLogWriter(); // Доказательство OCP

var processor = new LogProcessor(parser, filter, formatter, writer);

string[] lines = {
    "2026-11-29 10:00:00 INFO User logged in",
    "2026-11-29 10:05:00 DEBUG Cache hit",
    "2026-11-29 10:10:00 ERROR Database failed"
};

foreach (var line in lines)
{
    processor.ProcessLine(line);
}
