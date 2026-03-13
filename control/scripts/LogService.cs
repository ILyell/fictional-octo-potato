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
