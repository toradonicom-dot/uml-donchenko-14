using System.Text.Json;
using LogHub;
using LogHub.Filter;
using LogHub.Formatters;
using LogHub.Parsers;
using LogHub.Writers;
using Microsoft.Extensions.DependencyInjection;

var configPath = Path.GetFullPath(args.Length > 0 ? args[0] : "loghub.json");
using var document = JsonDocument.Parse(File.ReadAllText(configPath));
var settings = document.RootElement;
var columns = settings.GetProperty("columns");
int dateWidth = columns.GetProperty("dateWidth").GetInt32();
int levelWidth = columns.GetProperty("levelWidth").GetInt32();

var config = new ConfigService();
var profile = settings.GetProperty("profile").GetString()
    ?? throw new FormatException("В loghub.json не указан профиль.");
config.SetValue("profile", profile);

var services = new ServiceCollection();
services.AddSingleton<IConfigService>(config);
services.AddSingleton<ILogParser>(_ => new FixedWidthLogParser(dateWidth, levelWidth));
services.AddSingleton<ILogFilter>(_ => new LevelLogFilter("INFO"));
services.AddSingleton<ILogFormatter, JsonLogFormatter>();

switch (config.GetValue("profile"))
{
    case "console":
        services.AddSingleton<ILogWriter, ConsoleLogWriter>();
        break;
    case "file":
        var fileName = settings.GetProperty("outputFile").GetString()
            ?? throw new FormatException("В loghub.json не указан выходной файл.");
        var outputPath = Path.Combine(Path.GetDirectoryName(configPath)!, fileName);
        services.AddSingleton<ILogWriter>(_ => new FileLogWriter(outputPath));
        break;
    default:
        throw new FormatException($"Неизвестный профиль: {profile}");
}

services.AddSingleton<LogProcessor>();
using var provider = services.BuildServiceProvider();
var processor = provider.GetRequiredService<LogProcessor>();

Console.WriteLine($"Профиль: {profile}");
string[] lines =
{
    "2026-11-29 10:00:00 INFO  User logged in",
    "2026-11-29 10:05:00 DEBUG Cache hit",
    "2026-11-29 10:10:00 ERROR Database failed"
};

foreach (var line in lines)
{
    processor.ProcessLine(line);
}