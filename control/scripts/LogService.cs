using Godot;
using System;

public partial class LogService : Node
{
	public static ILogger Instance { get; set; }

	public static void Log(LogLevel level, string message, string category) => Instance.Log(level, message, category);


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = new Logger(
			new ILogSink[]
			{
				new GodotConsoleSink()
			},
			LogLevel.Debug
		);

		Instance.Info("Logger initialized", "Bootstrap");
	}

}

public static class Log
{    public static void Trace(string message, string category)
        => LogService.Instance.Trace(message, category);
    public static void Debug(string message, string category)
        => LogService.Instance.Debug(message, category);

    public static void Info(string message, string category)
        => LogService.Instance.Info(message, category);

    public static void Warning(string message, string category)
        => LogService.Instance.Warning(message, category);

    public static void Error(string message, string category)
        => LogService.Instance.Error(message, category);

	public static void Critcal(string message, string category)
        => LogService.Instance.Critical(message, category);

}
