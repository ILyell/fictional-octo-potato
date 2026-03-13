using System;
using System.Collections.Generic;
using Godot;
using System.IO;

public enum LogLevel
{
    Trace,
    Debug,
    Info,
    Warning,
    Error,
    Critical,
    None
}

public interface ILogger
{
    LogLevel MinimumLevel { get; set; }

    void Log(LogLevel level, string message, string category = "App");
    void Trace(string message, string category = "App");
    void Debug(string message, string category = "App");
    void Info(string message, string category = "App");
    void Warning(string message, string category = "App");
    void Error(string message, string category = "App");
    void Critical(string message, string category = "App");
}
public class Logger : ILogger
{
    public LogLevel MinimumLevel { get; set; } = LogLevel.Info;
    private readonly List<ILogSink> _sinks = new();

    public Logger(IEnumerable<ILogSink> sinks, LogLevel minimumLevel = LogLevel.Info)
    {
        _sinks.AddRange(sinks);
        MinimumLevel = minimumLevel;
    }

    public void Log(LogLevel level, string message, string category = "App")
    {
        if (level < MinimumLevel || MinimumLevel == LogLevel.None)
            return;

        string formatted = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] [{category}] {message}";

        foreach (var sink in _sinks)
            sink.Write(level, formatted);
    }

    public void Trace(string message, string category = "App") => Log(LogLevel.Trace, message, category);
    public void Debug(string message, string category = "App") => Log(LogLevel.Debug, message, category);
    public void Info(string message, string category = "App") => Log(LogLevel.Info, message, category);
    public void Warning(string message, string category = "App") => Log(LogLevel.Warning, message, category);
    public void Error(string message, string category = "App") => Log(LogLevel.Error, message, category);
    public void Critical(string message, string category = "App") => Log(LogLevel.Critical, message, category);
}