using System;
using System.Collections.Concurrent;

namespace LogHub;

public sealed class LazyConfigService : IConfigService
{
    private static readonly Lazy<LazyConfigService> singleton =
        new(() => new LazyConfigService());

    private readonly ConcurrentDictionary<string, string> values = new();

    private LazyConfigService()
    {
    }

    public static LazyConfigService Instance()
    {
        return singleton.Value;
    }

    public string? GetValue(string key)
    {
        return values.TryGetValue(key, out var value) ? value : null;
    }

    public void SetValue(string key, string value)
    {
        values[key] = value;
    }
}