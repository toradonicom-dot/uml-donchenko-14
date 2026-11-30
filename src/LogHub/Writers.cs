namespace LogHub.Writers;

public interface ILogWriter
{
    void Write(string message);
}

public class ConsoleLogWriter : ILogWriter
{
    public void Write(string message) => Console.WriteLine(message);
}

public class TelegramLogWriter : ILogWriter
{
    public void Write(string message)
    {
        Console.WriteLine($"[TELEGRAM] {message}");
    }
}