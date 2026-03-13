using Godot;

public class GodotConsoleSink : ILogSink
{
    public void Write(LogLevel level, string formattedMessage)
    {
        switch (level)
        {
            case LogLevel.Warning:
                GD.PushWarning(formattedMessage);
                break;
            case LogLevel.Error:
                GD.PushError(formattedMessage);
                break;
            case LogLevel.Critical:
                GD.PrintRich(formattedMessage, Colors.Red);
                break;
            default:
                GD.Print(formattedMessage);
                break;
        }
    }
}