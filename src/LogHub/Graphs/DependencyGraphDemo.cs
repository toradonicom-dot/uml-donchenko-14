// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
namespace LogHub.Graphs;

internal static class DependencyGraphDemo
{
    public static void Run()
    {
        var graph = new DependencyGraph();
        var processor = new Node("LogProcessor");
        var importer = new Node("FixedWidthLogImporter");
        var parser = new Node("FixedWidthLogParser");
        var filter = new Node("LevelLogFilter");
        var formatter = new Node("JsonLogFormatter");
        var writer = new Node("ConsoleLogWriter");

        graph.AddDependency(processor, importer);
        graph.AddDependency(processor, filter);
        graph.AddDependency(processor, formatter);
        graph.AddDependency(processor, writer);
        graph.AddDependency(importer, parser);

        Console.WriteLine($"DFS (yield): {string.Join(" → ", graph.DepthFirst(processor))}");
        Console.WriteLine($"DFS (вручную): {string.Join(" → ", graph.DepthFirstManual(processor))}");
        Console.WriteLine($"BFS (yield): {string.Join(" → ", graph.BreadthFirst(processor))}");
        Console.WriteLine($"BFS (вручную): {string.Join(" → ", graph.BreadthFirstManual(processor))}");

        Console.WriteLine("Вложенный обход зависимостей:");
        foreach (var service in graph.DepthFirst(processor))
        {
            foreach (var dependency in graph.BreadthFirst(service).Skip(1))
                Console.WriteLine($"{service} → {dependency}");
        }

        // Моделируем ошибочную зависимость в графе, оставляя DI приложения без цикла.
        graph.AddDependency(parser, processor);
        Console.WriteLine($"Циклическая зависимость: {string.Join(" → ", graph.FindCycle())}");
        Console.WriteLine($"DFS при цикле: {string.Join(" → ", graph.DepthFirst(processor))}");
    }
}
