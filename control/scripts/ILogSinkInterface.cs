public interface ILogSink
{
    void Write(LogLevel level, string formattedMessage);
}