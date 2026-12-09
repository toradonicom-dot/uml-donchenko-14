using System.Text.Json;
using LogHub;
using LogHub.Filter;
using LogHub.Formatters;
using LogHub.Graphs;
using LogHub.Import;
using LogHub.Parsers;
using LogHub.Writers;
using Microsoft.Extensions.DependencyInjection;

// Демонстрация графа и выбор импортёра подготовлены с ChatGPT (https://chatgpt.com/).
if (args.FirstOrDefault() == "--graph")
{
    DependencyGraphDemo.Run();
    return;
}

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
var fixedWidthParser = new FixedWidthLogParser(dateWidth, levelWidth);
services.AddSingleton<IConfigService>(config);
services.AddSingleton<ILogParser>(fixedWidthParser);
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

var demoLogs = """
    2026-11-29 10:00:00 INFO  User logged in
    2026-11-29 10:05:00 DEBUG Cache hit
    2026-11-29 10:10:00 ERROR Database failed
    """;

var sourceName = args.ElementAtOrDefault(1) ?? "memory";
var sourcePath = args.ElementAtOrDefault(2);
TextReader OpenInputFile() => File.OpenText(sourcePath
    ?? throw new ArgumentException($"Укажи путь к входному файлу для источника {sourceName}."));

var importers = new Dictionary<string, Func<ILogImporter>>(StringComparer.OrdinalIgnoreCase)
{
    ["fixed-width"] = () => new FixedWidthLogImporter(OpenInputFile, fixedWidthParser),
    ["json"] = () => new JsonLinesLogImporter(OpenInputFile),
    ["memory"] = () => new InMemoryLogImporter(demoLogs, fixedWidthParser)
};

var createImporter = importers.GetValueOrDefault(sourceName)
    ?? throw new ArgumentException($"Неизвестный источник {sourceName}. Доступны: {string.Join(", ", importers.Keys)}.");
Console.WriteLine($"Профиль: {profile}");
var result = processor.Process(createImporter());
Console.WriteLine($"Источник: {sourceName}. Импортировано: {result.Imported}, отклонено: {result.Rejected}.");
