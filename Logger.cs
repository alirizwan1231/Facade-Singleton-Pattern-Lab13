namespace FacadeSingletonPatternLab13;

// Singleton pattern: only ONE object of this class can ever exist.
// The constructor is private, so nobody can use "new Logger()".
// Everyone gets the same shared object through Logger.Instance.
public sealed class Logger
{
    private static Logger? _instance;
    private int _messageCount;

    private Logger()
    {
        Console.WriteLine("Logger object created (this happens only once).");
    }

    public static Logger Instance
    {
        get
        {
            // Create the object only the first time it is asked for.
            _instance ??= new Logger();
            return _instance;
        }
    }

    public void Log(string message)
    {
        _messageCount++;
        Console.WriteLine($"[Log {_messageCount}] {message}");
    }
}
