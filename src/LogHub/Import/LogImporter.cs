// Реализация подготовлена с ChatGPT (https://chatgpt.com/).
using LogHub.Parsers;

namespace LogHub.Import;

public abstract class LogImporter : ILogImporter
{
    // The template owns the reader and releases it even if a step or the consumer throws.
    public ImportResult Import(Action<LogEntry> consume)
    {
        ArgumentNullException.ThrowIfNull(consume);
        using var source = Open();
        int imported = 0;
        int rejected = 0;

        try
        {
            while (Read(source) is { } line)
            {
                LogEntry entry;
                try
                {
                    entry = Parse(line);
                }
                catch (FormatException)
                {
                    rejected++;
                    continue;
                }

                if (!Validate(entry))
                {
                    rejected++;
                    continue;
                }

                consume(entry);
                imported++;
            }

            return new ImportResult(imported, rejected);
        }
        finally
        {
            Close(source);
        }
    }

    protected abstract TextReader Open();
    protected abstract string? Read(TextReader source);
    protected abstract LogEntry Parse(string line);
    protected virtual void Close(TextReader source) => source.Close();
    protected virtual bool Validate(LogEntry entry) => true;
}
