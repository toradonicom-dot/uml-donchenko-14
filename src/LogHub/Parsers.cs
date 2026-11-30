namespace LogHub.Parsers;

public interface ILogParser
{
    LogEntry Parse(string line);
}

public class LogEntry
{
    public DateTime Date { get; set; }
    public string Level { get; set; } = "";
    public string Message { get; set; } = "";
}

public class SimpleLogParser : ILogParser
{
    public LogEntry Parse(string line)
    {
        var parts = line.Split(' ', 4);
        string level = "INFO";
        string message = line;

        if (parts.Length >= 4)
        {
            if (parts[1].Contains(":"))
            {
                level = parts[2];
                message = parts[3];
            }
            else
            {
                level = parts[1];
                message = string.Join(" ", parts.Skip(2));
            }
        }

        return new LogEntry
        {
            Date = DateTime.TryParse(parts[0], out var d) ? d : DateTime.Now,
            Level = level,
            Message = message
        };
    }
}