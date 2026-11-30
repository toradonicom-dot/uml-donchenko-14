using LogHub.Parsers;

namespace LogHub.Filter;

public interface ILogFilter
{
    bool IsMatch(LogEntry entry);
}

public class LevelLogFilter : ILogFilter
{
    private readonly string _minLevel;
    public LevelLogFilter(string minLevel) => _minLevel = minLevel;
    
    public bool IsMatch(LogEntry entry)
    {
        return entry.Level != "DEBUG"; 
    }
}