namespace InterfacesDemo;

public interface IPayable
{
    void Pay(decimal amount);
}

public sealed class CreditCard : IPayable
{
    public void Pay(decimal amount) => Console.WriteLine($"Demo card payment: {amount:F2}");
}

public sealed class Cash : IPayable
{
    public void Pay(decimal amount) => Console.WriteLine($"Demo cash payment: {amount:F2}");
}

public interface ILogger
{
    void Log(string message);
}

public sealed class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}

public sealed class FileLogger(string fileName) : ILogger
{
    public void Log(string message) => File.AppendAllText(fileName, message + Environment.NewLine);
}
