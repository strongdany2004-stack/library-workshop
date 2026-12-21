namespace InterfacesDemo.Legacy;

public interface IDevice
{
    void Print();
    void Scan();
    void Fax();
}

public sealed class Printer : IDevice
{
    public void Print() => Console.WriteLine("Legacy printer: printing");
    public void Scan() { }
    public void Fax() { }
}

public sealed class Scanner : IDevice
{
    public void Print() { }
    public void Scan() => Console.WriteLine("Legacy scanner: scanning");
    public void Fax() { }
}
