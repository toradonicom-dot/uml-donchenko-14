namespace LogHub.Writers;

public sealed class FileLogWriter : ILogWriter
{
    private readonly string filePath;

    public FileLogWriter(string filePath)
    {
        this.filePath = filePath;
    }

    public void Write(string message)
    {
        File.AppendAllText(filePath, message + Environment.NewLine);
    }
}