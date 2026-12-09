using System.Globalization;

namespace LogHub.Parsers;

public sealed class FixedWidthLogParser : ILogParser
{
    private readonly int dateWidth;
    private readonly int levelWidth;

    public FixedWidthLogParser(int dateWidth, int levelWidth)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dateWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(levelWidth);

        this.dateWidth = dateWidth;
        this.levelWidth = levelWidth;
    }

    public LogEntry Parse(string line)
    {
        // Между колонками даты, уровня и сообщения — по одному пробелу.
        if (line.Length < (long)dateWidth + levelWidth + 2)
            throw new FormatException("Строка короче заданной схемы колонок.");

        int levelStart = dateWidth + 1;
        int levelEnd = levelStart + levelWidth;

        if (line[dateWidth] != ' ' || line[levelEnd] != ' ')
            throw new FormatException("Нарушены границы колонок.");

        return new LogEntry
        {
            Date = DateTime.ParseExact(
                line[..dateWidth].Trim(),
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture),
            Level = line[levelStart..levelEnd].Trim(),
            Message = line[(levelEnd + 1)..]
        };
    }
}