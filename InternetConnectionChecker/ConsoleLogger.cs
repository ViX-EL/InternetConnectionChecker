using Utilities.ConsoleWriters;

class ConsoleLogger : ILogger
{
    private readonly object _locker;

    public ConsoleLogger(Object? locker = null)
    {
        _locker = locker ?? new object();
    }
    public void LogError(string message)
    {
        ConsoleColorsPrinter.WriteLine(message, ConsoleColor.Red, _locker);
    }

    public void LogInfo(string message)
    {
        Console.WriteLine(message);
    }

}